using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth2D : MonoBehaviour
{
    [Header("Vida del Enemigo")]
    [SerializeField] private int maxHealth = 60;
    [SerializeField] private int currentHealth;

    [Header("Barra de Vida Superior (Opcional)")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Transform healthBarRoot;
    [SerializeField] private bool hideBarWhenFull = false;

    public event Action OnEnemyDied;

    private bool isDead = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateBarVisibility();
    }

    private void LateUpdate()
    {
        // Evita que la barra se invierta o gire cuando el enemigo hace Flip en Y
        if (healthBarRoot != null)
        {
            healthBarRoot.rotation = Quaternion.identity;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        UpdateBarVisibility();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateBarVisibility()
    {
        if (healthBarRoot == null) return;

        if (hideBarWhenFull)
        {
            healthBarRoot.gameObject.SetActive(currentHealth < maxHealth && !isDead);
        }
        else
        {
            healthBarRoot.gameObject.SetActive(!isDead);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        OnEnemyDied?.Invoke();
        Destroy(gameObject);
    }
}