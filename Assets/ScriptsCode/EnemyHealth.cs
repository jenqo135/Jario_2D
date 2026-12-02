using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    private int currentHp;

    private void Awake()
    {
        currentHp = stats != null ? stats.maxHp : 2;
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        if (currentHp > 0)
        {
            GetComponent<HitFlash>()?.Flash();
            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayHitJuice(transform.position, true);
        }
        else
        {
            if (JuiceManager.Instance != null)
                JuiceManager.Instance.PlayDeathJuice(transform.position);

            Destroy(gameObject);
        }
    }
}