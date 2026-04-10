using UnityEngine;
using Pathfinding;
using System.IO;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
 
    public Transform target;

    public float speed = 200f;
    public float nextWaypointDistance = 3f;

    public Transform enemyGFX;

    Pathfinding.Path path;
    int currentWaypoint = 0;
    //bool reachedEndOfPath = false;


    Seeker seeker;
    Rigidbody2D rb;

    [Header("Attack Settings")]
    public float minAttackInterval = 2f; // Tempo minimo tra un attacco e l'altro
    public float maxAttackInterval = 5f; // Tempo massimo
    public float attackSpeedMultiplier = 2f; // Di quanto si moltiplica la velocità durante l'attacco
    public float attackDuration = 0.5f; // Quanto dura l'accelerazione (dovrebbe combaciare con la durata dell'animazione)

    private float originalSpeed;
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;

        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        anim = GetComponentInChildren<Animator>();
        originalSpeed = speed;

        InvokeRepeating("UpdatePath", 0f, .5f);

        StartCoroutine(RandomAttackRoutine());
    }

    private IEnumerator RandomAttackRoutine()
    {
        while (true) // Ciclo infinito finché l'oggetto esiste
        {
            // 1. Aspetta un tempo casuale
            float waitTime = Random.Range(minAttackInterval, maxAttackInterval);
            yield return new WaitForSeconds(waitTime);

            // Controllo di sicurezza: se il nemico è morto (lo script viene disabilitato da EnemyHealth), ferma l'attacco
            if (!this.enabled) yield break;

            // 2. Fai partire l'animazione e aumenta la velocità
            if (anim != null) anim.SetTrigger("attack2");
            speed = originalSpeed * attackSpeedMultiplier;

            // 3. Aspetta che l'attacco/animazione finisca
            yield return new WaitForSeconds(attackDuration);

            // 4. Riporta la velocità alla normalità
            speed = originalSpeed;
        }
    }

    void UpdatePath()
    {
        if (seeker.IsDone())
        seeker.StartPath(rb.position, target.position, OnPathComplete);
    }

    void OnPathComplete(Pathfinding.Path p)
    {
        if(!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            //reachedEndOfPath = true;
            return;
        }

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.deltaTime;

        rb.AddForce(force);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

        if (rb.linearVelocity.x >= 0.1f)
        {
            enemyGFX.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (rb.linearVelocity.x <= -0.1f)
        {
            enemyGFX.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}
