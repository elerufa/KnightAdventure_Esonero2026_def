using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{

    [Header("Health & Combat")]
    public int maxLives = 3;
    private int currentLives;
    private Vector3 respawnPoint;

    [Header("UI")]
    public GameObject[] heartImages;
    public GameObject defeatPanel;

    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

    [Header("Companion")]
    public Transform childTransform;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isAttacking;
    private bool FacingRight = true;

    [Header("Dialogue Info")]
    [SerializeField] private Dialogue dialogueManager;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float doubleJumpForce;
    private float xInput;
    public bool canDoubleJump;

    [Header("Collision Info")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private LayerMask whatIsGround;
    private bool isGrounded;
    private bool isAirborn;
    private bool isWallDetected;

    [Header("Wall interactions")]
    [SerializeField] private float wallJumpDuration = .3f;
    [SerializeField] private Vector2 wallJumpForce;
    private bool isWallJumping;

    private int FacingDirection = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        currentLives = maxLives;
        respawnPoint = transform.position;
    }

    private void FixedUpdate()
    {
        WallSlide();
        HandleMovement();
        HandleAnimation();
    }

    void Update()
    {
        CheckInput();
        RayCast();
        AirbornStatus();

        HandleAttack();
    }

    private void CheckInput()
    {
        if (dialogueManager != null && dialogueManager.dialogueActive)
        {
            xInput = 0;
            return;
        }

        xInput = Input.GetAxisRaw("Horizontal");

        if (xInput < 0 && FacingRight || xInput > 0 && !FacingRight)
        {
            Flip();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            JumpButton();
        }
    }

    private void HandleMovement()
    {
        if (isWallJumping) return;

        if (isAttacking || (dialogueManager != null && dialogueManager.dialogueActive))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
            return;
        }

        rb.linearVelocity = new Vector2(xInput * speed, rb.linearVelocity.y);
    }

    private void HandleAttack()
    {
        if (dialogueManager != null && dialogueManager.dialogueActive)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && !isWallDetected)
        {
            if (!isGrounded && rb.linearVelocity.y < 0) return;

            anim.SetTrigger("attack");
        }
    }

    private void RayCast()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround).collider != null;
        isWallDetected = Physics2D.Raycast(transform.position, Vector2.right * FacingDirection, wallCheckDistance, whatIsGround);
    }

    private void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0, 180, 0);
        FacingRight = !FacingRight;
    }

    private void JumpButton()
    {
        if (isGrounded) Jump();
        else if (isWallDetected) WallJump();
        else if (canDoubleJump) DoubleJump();
    }

    void Jump() => rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    void DoubleJump() { canDoubleJump = false; rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce); }

    private void AirbornStatus()
    {
        if (isGrounded && isAirborn) { isAirborn = false; canDoubleJump = true; }
        if (!isGrounded && !isAirborn) isAirborn = true;
    }

    private void WallSlide()
    {
        if (isWallDetected && rb.linearVelocity.y < 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
    }

    private void WallJump()
    {
        rb.linearVelocity = new Vector2(wallJumpForce.x * -FacingDirection, wallJumpForce.y);
        Flip();
        StartCoroutine(WallJumpRoutine());
    }

    private IEnumerator WallJumpRoutine()
    {
        isWallJumping = true;
        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }

    void HandleAnimation()
    {
        // Corretto il Mathf.Abs così funziona in entrambe le direzioni
        anim.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isWallSlide", isWallDetected && rb.linearVelocity.y < 0);
    }

    public void TakeDamage(int damage)
    {
        currentLives -= damage;
        anim.SetTrigger("hurt");

        isAttacking = false;

        UpdateHealthUI();

        if (currentLives <= 0)
        {
            // ATTIVA IL PANNELLO SCONFITTA:
            if (defeatPanel != null) defeatPanel.SetActive(true);
            Time.timeScale = 0f; // Blocca il tempo
        }
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        currentLives = maxLives;
        rb.linearVelocity = Vector2.zero;

        UpdateHealthUI();

        if (childTransform != null)
        {
            childTransform.position = respawnPoint;

            // SBLOCCA IL BAMBINO
            childTransform.GetComponent<ChildAI>().SetParkourWait(false);
        }
    }

    public void DamageEnemy()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<EnemyHealth>().TakeDamage(1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    public void StartAttack() => isAttacking = true;
    public void EndAttack() => isAttacking = false;

    private void UpdateHealthUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentLives)
            {
                heartImages[i].SetActive(true);
            }
            else
            {
                heartImages[i].SetActive(false);
            }
        }
    }

    public void SetRespawnPoint(Vector3 newPoint)
    {
        respawnPoint = newPoint;
    }

    // --- GESTIONE OSTACOLI MORTALI ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Death"))
        {
            currentLives--;
            anim.SetTrigger("hurt");
            UpdateHealthUI();

            if (currentLives > 0)
            {
                transform.position = respawnPoint;
                rb.linearVelocity = Vector2.zero;

                if (childTransform != null)
                {
                    childTransform.position = respawnPoint;

                    // SBLOCCA IL BAMBINO ANCHE QUI:
                    childTransform.GetComponent<ChildAI>().SetParkourWait(false);
                }
            }
            else
            {
                if (defeatPanel != null) defeatPanel.SetActive(true);
                Time.timeScale = 0f; // Blocca il tempo
            }
        }
    }
}