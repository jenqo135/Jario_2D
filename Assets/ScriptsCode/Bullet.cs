using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;
    private Rigidbody2D rb;
    private Coroutine lifeCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        if (rb != null && stats != null)
            rb.linearVelocity = transform.right * stats.bulletSpeed;

        lifeCoroutine = StartCoroutine(AutoReturnRoutine(3f));
    }

    private void OnDisable()
    {
        if (lifeCoroutine != null)
            StopCoroutine(lifeCoroutine);
    }

    private IEnumerator AutoReturnRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (ObjectPool.Instance != null)
            ObjectPool.Instance.ReturnBullet(gameObject);
        else
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(1);
            ReturnToPool();
            return;
        }

        BossController boss = other.GetComponent<BossController>();
        if (boss != null)
        {
            boss.TakeDamage(1);
            ReturnToPool();
            return;
        }

        if (!other.isTrigger)
        {
            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayHitJuice(transform.position, false);
            ReturnToPool();
        }
    }
}