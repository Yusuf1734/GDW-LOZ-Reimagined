using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4.5f;
    [SerializeField] private float patrolDistance = 2f;
    [SerializeField] private float chaseDistance = 9f;

    [Header("ContactDamage")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private string playerTag = "Player";
    [Header("KB")]
    [SerializeField] private float kbForce = 8f;
    [SerializeField] private float kbTime = 0.15f;
    [Header("Experience")]
    [SerializeField] private int xpReward = 25;

    private float kbTimer;

    private int currentHealth;
    private float startX;
    private int moveDirection = 1;
    private float DamageImmunity;
    private bool WasChasing;
    private Rigidbody2D rb;
    private Transform player;
    private PlayerLevel playerLevel;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        startX = transform.position.x;

        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerLevel = playerObject.GetComponent<PlayerLevel>();
        }
            
    }
    private void FixedUpdate()
    {
        if (kbTimer > 0f)
        {
            kbTimer -= Time.deltaTime;
            return;
        }
        bool Chasing = (player != null && Vector2.Distance(rb.position, player.position) < chaseDistance);
        if (Chasing)
        {
            Vector2 dir = ((Vector2)player.position - rb.position).normalized;
            rb.linearVelocity = dir * chaseSpeed;
        }
        else
        {
            if (WasChasing)
            {
                startX = rb.position.x;
            }
            Patrol();
        }
        WasChasing = Chasing;
    }
    private void Patrol()
    {
        float offset = rb.position.x - startX;
        if (offset >= patrolDistance)
        {
            moveDirection = -1;
        }
        else if (offset <= -patrolDistance)
        {
            moveDirection = 1;
        }
        rb.linearVelocity = new Vector2(moveDirection * patrolSpeed, 0f);
    }
    public void takeDamage(int amount, Vector2 kbDir)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. Remaining HP: {Mathf.Max(currentHealth, 0)}/{maxHealth}");

        if (currentHealth <= 0)
        {
            if (playerLevel != null)
            {
                playerLevel.AddXP(xpReward);
            }
            Destroy(gameObject);
        }
        rb.linearVelocity = kbDir.normalized * kbForce;
        kbTimer = kbTime;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }
    private void TryDamagePlayer(Collider2D other)
    {
        if (Time.time < DamageImmunity) return;
        if (!other.CompareTag(playerTag)) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null && other.attachedRigidbody != null)
        {
            playerHealth = other.attachedRigidbody.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
            DamageImmunity = Time.time + damageCooldown;
        }
    }
}
