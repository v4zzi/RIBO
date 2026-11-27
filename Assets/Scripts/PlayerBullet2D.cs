using UnityEngine;

public class PlayerBullet2D : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private string enemyTag = "Enemy";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        if (other.CompareTag(enemyTag))
        {
            EnemyHealth2D enemyHealth = other.GetComponent<EnemyHealth2D>();
            if (enemyHealth == null)
            {
                enemyHealth = other.GetComponentInParent<EnemyHealth2D>();
            }

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}