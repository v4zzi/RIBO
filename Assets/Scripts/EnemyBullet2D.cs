using UnityEngine;

public class EnemyBullet2D : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(enemyTagOrSelf())) return;

        if (other.CompareTag(playerTag))
        {
            PlayerCombat2D playerCombat = other.GetComponent<PlayerCombat2D>();
            if (playerCombat == null)
            {
                playerCombat = other.GetComponentInParent<PlayerCombat2D>();
            }

            if (playerCombat != null)
            {
                playerCombat.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }

    private string enemyTagOrSelf()
    {
        return "Enemy";
    }
}