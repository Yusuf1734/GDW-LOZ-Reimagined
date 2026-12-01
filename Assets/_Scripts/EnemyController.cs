using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 5;

    [Header("Patrol Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float patrolDistance = 2f;

    [Header("Contact Damage")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private string playerTag = "Player";

    private int currentHealth;
    private float startX;
    private int moveDirection = 1; // 1 = right, -1 = left
    private float nextDamageTime;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        startX = transform.position.x;
    }

    private void FixedUpdate()
    {
        float offsetFromStart = transform.position.x - startX;

        if (offsetFromStart >= patrolDistance)
        {
            moveDirection = -1;
        }
        else if (offsetFromStart <= -patrolDistance)
        {
            moveDirection = 1;
        }

        if (rb != null)
        {
            float verticalVel = rb.bodyType == RigidbodyType2D.Kinematic ? 0f : rb.linearVelocity.y;
            rb.linearVelocity = new Vector2(moveDirection * moveSpeed, verticalVel);
        }
        else
        {
            transform.Translate(Vector2.right * (moveDirection * moveSpeed * Time.fixedDeltaTime));
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. Remaining HP: {Mathf.Max(currentHealth, 0)}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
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
        if (Time.time < nextDamageTime) return;
        if (!other.CompareTag(playerTag)) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null && other.attachedRigidbody != null)
        {
            playerHealth = other.attachedRigidbody.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}