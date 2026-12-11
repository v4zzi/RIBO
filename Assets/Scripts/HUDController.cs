using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Fuente de Datos")]
    [SerializeField] private PlayerCombat2D playerCombat;

    [Header("Elementos de Vida")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Slider healthSlider;

    [Header("Elementos de Munición")]
    [SerializeField] private TextMeshProUGUI ammoText;

    private void OnEnable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnStatsChanged += UpdateHUD;
            UpdateHUD(
                playerCombat.CurrentHealth,
                playerCombat.MaxHealth,
                playerCombat.CurrentAmmo,
                playerCombat.MagazineSize,
                playerCombat.ReserveAmmo
            );
        }
    }

    private void OnDisable()
    {
        if (playerCombat != null)
        {
            playerCombat.OnStatsChanged -= UpdateHUD;
        }
    }

    private void UpdateHUD(int currentHealth, int maxHealth, int currentAmmo, int magazineSize, int reserveAmmo)
    {
        if (healthText != null)
        {
            healthText.text = $"Vida: {currentHealth} / {maxHealth}";
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (ammoText != null)
        {
            ammoText.text = $"Balas: {currentAmmo} / {reserveAmmo}";
        }
    }
    public void SetTargetCombat(PlayerCombat2D newCombat)
    {
        if (playerCombat != null)
        {
            playerCombat.OnStatsChanged -= UpdateHUD;
        }

        playerCombat = newCombat;

        if (playerCombat != null)
        {
            playerCombat.OnStatsChanged += UpdateHUD;
            UpdateHUD(
                playerCombat.CurrentHealth,
                playerCombat.MaxHealth,
                playerCombat.CurrentAmmo,
                playerCombat.MagazineSize,
                playerCombat.ReserveAmmo
            );
        }
    }
}