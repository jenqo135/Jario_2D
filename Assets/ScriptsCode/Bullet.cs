using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    void Start()
    {

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.right * stats.bulletSpeed;
        }

        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        // 1. Попадание в обычного врага (Enemy, EnemyCharger, EnemyShooter)
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(1);
            Destroy(gameObject);
            return;
        }

        // 2. Попадание в Босса
        BossController boss = other.GetComponent<BossController>();
        if (boss != null)
        {
            boss.TakeDamage(1);
            Destroy(gameObject);
            return;
        }

        // 3. Попадание в стену или землю (если это не триггер-монета)
        if (!other.isTrigger)
        {
            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayHitJuice(transform.position, false);
            Destroy(gameObject);
        }
    }
}