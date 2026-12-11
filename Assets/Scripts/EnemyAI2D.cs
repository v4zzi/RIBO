using UnityEngine;

public class EnemyAI2D : MonoBehaviour
{
    private enum State { Patrol, Chase, Attack }

    public Rigidbody2D rb;
    [SerializeField] private bool isFacingRight = true;

    [Header("Objetivo y Rangos")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 9f;
    [SerializeField] private float attackRange = 5.5f;

    [Header("Movimiento y Patrulla")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float patrolDistance = 4f;

    [Header("Ataque")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject enemyProjectilePrefab;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float attackCooldown = 1.4f;

    private State currentState = State.Patrol;
    private Vector2 startPos;
    private int patrolDir = 1;
    private float nextAttackTime;
    private EnemyHealth2D enemyHealth;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth2D>();
    }

    private void OnEnable()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 1f;
            rb.linearVelocity = Vector2.zero;
        }

        startPos = transform.position;
        isFacingRight = Mathf.Cos(transform.eulerAngles.y * Mathf.Deg2Rad) >= 0f;
        FindCurrentPlayer();
    }

    public void FindCurrentPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        player = (p != null && p != gameObject) ? p.transform : null;
    }

    private void Update()
    {
        if (enemyHealth != null && enemyHealth.CurrentHealth <= 0) return;

        // Si el objetivo cambió de tag tras una transferencia, buscamos al nuevo "Player"
        if (player == null || !player.CompareTag("Player") || player == transform)
        {
            FindCurrentPlayer();
            if (player == null) return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= attackRange)
            currentState = State.Attack;
        else if (dist <= detectionRange)
            currentState = State.Chase;
        else
            currentState = State.Patrol;

        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
            case State.Attack:
                Attack();
                break;
        }
    }

    private void Patrol()
    {
        float offsetX = transform.position.x - startPos.x;
        if (offsetX > patrolDistance) patrolDir = -1;
        else if (offsetX < -patrolDistance) patrolDir = 1;

        transform.position += Vector3.right * patrolDir * moveSpeed * Time.deltaTime;
        FaceDirection(patrolDir);
    }

    private void Chase()
    {
        float dirX = Mathf.Sign(player.position.x - transform.position.x);
        if (Mathf.Abs(player.position.x - transform.position.x) > 0.05f)
        {
            transform.position += Vector3.right * dirX * moveSpeed * Time.deltaTime;
            FaceDirection(dirX);
        }
    }

    private void Attack()
    {
        float toPlayerX = player.position.x - transform.position.x;
        if (Mathf.Abs(toPlayerX) > 0.01f)
        {
            FaceDirection(Mathf.Sign(toPlayerX));
        }

        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        if (enemyProjectilePrefab != null && firePoint != null)
        {
            Vector2 dir = (player.position - firePoint.position).normalized;
            GameObject proj = Instantiate(enemyProjectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D projRb = proj.GetComponent<Rigidbody2D>();
            if (projRb != null)
            {
                projRb.linearVelocity = dir * projectileSpeed;
            }
            Destroy(proj, 3f);
        }
    }

    private void FaceDirection(float dirX)
    {
        if (dirX > 0f && !isFacingRight) Flip();
        else if (dirX < 0f && isFacingRight) Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0f, 180f, 0f);
    }
}