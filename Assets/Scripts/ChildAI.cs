using UnityEngine;
using Pathfinding;

public class ChildAI : MonoBehaviour
{
    [Header("Target & Distanza")]
    public Transform target;
    public float stopDistance = 2f;

    [Header("Movimento")]
    public float speed = 250f;
    public float nextWaypointDistance = 1f;
    public Transform childGFX; // La grafica del bambino

    [Header("Gravità & Pavimento")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    public LayerMask whatIsGround;

    [Header("Teletrasporto (Catch-up)")]
    public float maxDistanceBeforeTeleport = 15f;
    public float teleportOffset = 2f;

    private Path path;
    private int currentWaypoint = 0;
    private Seeker seeker;
    private Rigidbody2D rb;
    private Animator anim;
    private Camera mainCam;

    private bool isGrounded;

    // Stati del bambino
    public bool isWaiting = false;

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        mainCam = Camera.main;

        InvokeRepeating("UpdatePath", 0f, 0.5f);
    }

    void UpdatePath()
    {
        // Se è in attesa, smette di calcolare percorsi verso di te
        if (seeker.IsDone() && target != null && !isWaiting)
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    void Update()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround).collider != null;

        HandleTeleport();
        UpdateAnimations();
    }

    void HandleTeleport()
    {
        // Disattiva il teletrasporto se ti sta aspettando
        if (target == null || isWaiting) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (distance > maxDistanceBeforeTeleport)
        {
            Vector3 screenPoint = mainCam.WorldToViewportPoint(transform.position);
            bool isOffScreen = screenPoint.x < 0 || screenPoint.x > 1 || screenPoint.y < 0 || screenPoint.y > 1;

            if (isOffScreen)
            {
                float playerDirection = Mathf.Sign(target.right.x);
                float directionOffset = (playerDirection > 0) ? -teleportOffset : teleportOffset;

                transform.position = new Vector2(target.position.x + directionOffset, target.position.y + 1f);
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    void FixedUpdate()
    {
        if (path == null || target == null || isWaiting) return;

        float distanceToPlayer = Vector2.Distance(rb.position, target.position);

        if (distanceToPlayer <= stopDistance)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (target.position.x > transform.position.x)
                childGFX.localScale = new Vector3(1f, 1f, 1f);
            else
                childGFX.localScale = new Vector3(-1f, 1f, 1f);

            return;
        }

        if (currentWaypoint >= path.vectorPath.Count) return;

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed * Time.fixedDeltaTime, rb.linearVelocity.y);

        if (rb.linearVelocity.x > 0.1f)
        {
            childGFX.localScale = new Vector3(-1f, 1f, -1f);
        }
        else if (rb.linearVelocity.x < -0.1f)
        {
            childGFX.localScale = new Vector3(1f, 1f, -1f);
        }

        float distanceToWaypoint = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);
        if (distanceToWaypoint < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    void UpdateAnimations()
    {
        if (anim != null)
        {
            anim.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
            anim.SetBool("isGrounded", isGrounded);
        }
    }

    public void SetParkourWait(bool state)
    {
        isWaiting = state;
        if (state)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (anim != null) anim.SetFloat("xVelocity", 0f);
        }
    }

    public void TeleportAfterParkour(Transform newPosition)
    {
        isWaiting = false;

        float playerDirection = Mathf.Sign(target.right.x);
        float directionOffset = (playerDirection > 0) ? -teleportOffset : teleportOffset;
        transform.position = new Vector2(target.position.x + directionOffset, target.position.y + 0.5f);

        rb.linearVelocity = Vector2.zero;
    }
}