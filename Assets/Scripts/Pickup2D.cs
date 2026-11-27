using UnityEngine;

public class Pickup2D : MonoBehaviour
{
    public enum PickupType { Ammo, Health }

    [SerializeField] private PickupType pickupType = PickupType.Ammo;
    [SerializeField] private int amount = 15;

    public void SetAmount(int newAmount)
    {
        if (newAmount > 0)
        {
            amount = newAmount;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerCombat2D combat = other.GetComponent<PlayerCombat2D>();
        if (combat == null) return;

        if (pickupType == PickupType.Ammo)
        {
            combat.AddAmmo(amount);
        }
        else if (pickupType == PickupType.Health)
        {
            combat.Heal(amount);
        }

        Destroy(gameObject);
    }
}