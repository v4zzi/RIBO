using UnityEngine;

public class EnemyLootDrop2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private EnemyHealth2D enemyHealth;
    [SerializeField] private GameObject ammoPickupPrefab;

    [Header("Configuración de Drop")]
    [SerializeField][Range(0f, 1f)] private float dropChance = 1f;
    [SerializeField] private int ammoAmount = 15;
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.25f, 0f);
    [SerializeField] private float dropUpwardForce = 3f;

    private void Awake()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponent<EnemyHealth2D>();
        }
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDied += HandleEnemyDied;
        }
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDied -= HandleEnemyDied;
        }
    }

    private void HandleEnemyDied()
    {
        if (ammoPickupPrefab == null) return;
        if (Random.value > dropChance) return;

        Vector3 spawnPos = transform.position + spawnOffset;
        GameObject droppedAmmo = Instantiate(ammoPickupPrefab, spawnPos, Quaternion.identity);

        // Configura la cantidad de munición si el pickup usa Pickup2D
        Pickup2D pickup = droppedAmmo.GetComponent<Pickup2D>();
        if (pickup != null)
        {
            pickup.SetAmount(ammoAmount);
        }

        // Pequeño impulso hacia arriba para que el drop se note en el escenario
        Rigidbody2D rb = droppedAmmo.GetComponent<Rigidbody2D>();
        if (rb != null && dropUpwardForce > 0f)
        {
            rb.AddForce(Vector2.up * dropUpwardForce, ForceMode2D.Impulse);
        }
    }
}