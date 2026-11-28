using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCombat2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Vida y Curación")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    [Header("Disparo y Munición")]
    [SerializeField] private int magazineSize = 10;
    [SerializeField] private int currentAmmo = 10;
    [SerializeField] private int reserveAmmo = 30;
    [SerializeField] private float fireCooldown = 0.2f;
    [SerializeField] private float projectileSpeed = 16f;

    public event Action<int, int, int, int, int> OnStatsChanged;

    private float nextFireTime;
    private bool isDead = false;


    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => magazineSize;
    public int ReserveAmmo => reserveAmmo;

    private void Awake()
    {
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        currentAmmo = Mathf.Clamp(currentAmmo, 0, magazineSize);
        reserveAmmo = Mathf.Max(0, reserveAmmo);
    }

    private void Start()
    {
        NotifyStatsChanged();
    }

    private void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    public void Shoot()
    {
        if (isDead) return;

        if (currentAmmo <= 0)
        {
            if (reserveAmmo > 0)
                Reload();
            return;
        }

        currentAmmo--;
        nextFireTime = Time.time + fireCooldown;
        NotifyStatsChanged();

        if (projectilePrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

            float dirX = Mathf.Cos(transform.eulerAngles.y * Mathf.Deg2Rad) >= 0f ? 1f : -1f;

            if (bulletRb != null)
            {
                bulletRb.linearVelocity = new Vector2(dirX * projectileSpeed, 0f);
            }

            Destroy(bullet, 3f);
        }
    }

    public void Reload()
    {
        if (isDead) return;

        int needed = magazineSize - currentAmmo;
        if (needed <= 0 || reserveAmmo <= 0) return;

        int toLoad = Mathf.Min(needed, reserveAmmo);
        currentAmmo += toLoad;
        reserveAmmo -= toLoad;
        NotifyStatsChanged();
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;
        reserveAmmo += amount;
        NotifyStatsChanged();
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        NotifyStatsChanged();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        NotifyStatsChanged();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("RIBO ha muerto.");
        RestartScene();

    }

    private void NotifyStatsChanged()
    {
        OnStatsChanged?.Invoke(currentHealth, maxHealth, currentAmmo, magazineSize, reserveAmmo);
    }
    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}