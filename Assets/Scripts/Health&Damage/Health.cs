using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class handles the health state of a game object.
/// Updated by The Apex Architect - Data-Driven UI Hook added.
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Team Settings")]
    public int teamId = 0;

    [Header("Health Settings")]
    public int defaultHealth = 1;
    public int maximumHealth = 1;
    public int currentHealth = 1;
    public float invincibilityTime = 3f;
    public bool isAlwaysInvincible = false;
    [SerializeField] private bool m_preventKnockback = true;

    [Header("Lives settings")]
    public bool useLives = false;
    public int currentLives = 3;
    public int maximumLives = 5;

    private float originalGravityScale = 1f; // Store original gravity scale

    void Start()
    {
        SetRespawnPoint(transform.position);

        // Store original gravity scale
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            originalGravityScale = rb.gravityScale;
        }
    }

    void Update()
    {
        InvincibilityCheck();
    }

    private float timeToBecomeDamagableAgain = 0;
    private bool isInvincableFromDamage = false;
    /// <summary>Trạng thái bất tử — dùng bởi PlayerBlinkEffect để nhấp nháy sprite.</summary>
    public bool IsInvincible => isInvincableFromDamage;

    private void InvincibilityCheck()
    {
        if (timeToBecomeDamagableAgain <= Time.time)
        {
            isInvincableFromDamage = false;
        }
    }

    private Vector3 respawnPosition;

    /// <summary>
    /// Description:
    /// Sets the checkpoint position where player will respawn.
    ///
    /// Inputs:
    /// Vector3 newRespawnPosition
    /// Returns:
    /// void (no return)
    /// </summary>
    public void SetRespawnPoint(Vector3 newRespawnPosition)
    {
        respawnPosition = newRespawnPosition;
    }

    /// <summary>
    /// Description:
    /// Respawns player at saved checkpoint position.
    /// Resets health, velocity, gravity, and re-enables movement/shooting components.
    /// Also resets firing input state.
    ///
    /// Inputs:
    /// none
    /// Returns:
    /// void (no return)
    /// </summary>
    void Respawn()
    {
        transform.position = respawnPosition;
        currentHealth = defaultHealth;

        // Reset velocity to prevent momentum after respawn
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = originalGravityScale;
        }

        // Re-enable player movement
        var playerMovement = GetComponent<Controller>();
        if (playerMovement != null)
            playerMovement.enabled = true;

        // Re-enable shooting
        var shootingController = GetComponent<ShootingController>();
        if (shootingController != null)
            shootingController.enabled = true;

        // Reset firing state
        var inputManager = FindObjectOfType<InputManager>();
        if (inputManager != null)
        {
            inputManager.firePressed = false;
            inputManager.fireHeld = false;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isInvincableFromDamage || isAlwaysInvincible) return;

        if (hitEffect != null) Instantiate(hitEffect, transform.position, transform.rotation, null);

        timeToBecomeDamagableAgain = Time.time + invincibilityTime;
        isInvincableFromDamage = true;

        if (m_preventKnockback)
        {
            var rb = GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
        currentHealth -= damageAmount;

        CheckDeath();
        GameManager.UpdateUIElements();
    }

    public void ReceiveHealing(int healingAmount)
    {
        currentHealth += healingAmount;
        if (currentHealth > maximumHealth) currentHealth = maximumHealth;
        CheckDeath();
        GameManager.UpdateUIElements();
    }

    [Header("Effects & Polish")]
    public GameObject deathEffect;
    public GameObject hitEffect;

    bool CheckDeath()
    {
        if (currentHealth <= 0)
        {
            Die();
            return true;
        }
        return false;
    }

    public void Die()
    {
        if (deathEffect != null) Instantiate(deathEffect, transform.position, transform.rotation, null);

        // Disable player movement when dead
        var playerMovement = GetComponent<Controller>();
        if (playerMovement != null) playerMovement.enabled = false;

        // Stop firing
        var shootingController = GetComponent<ShootingController>();
        if (shootingController != null) shootingController.enabled = false;

        // Stop velocity
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
        }

        if (useLives) HandleDeathWithLives();
        else HandleDeathWithoutLives();
    }

    void HandleDeathWithLives()
    {
        currentLives -= 1;
        GameManager.UpdateUIElements();

        if (currentLives > 0)
        {
            Respawn();
        }
        else
        {
            if (gameObject.tag == "Player" && GameManager.instance != null) GameManager.instance.GameOver();
            if (gameObject.GetComponent<Enemy>() != null) gameObject.GetComponent<Enemy>().DoBeforeDestroy();
            Destroy(this.gameObject);
        }
    }

    void HandleDeathWithoutLives()
    {
        if (gameObject.tag == "Player" && GameManager.instance != null) GameManager.instance.GameOver();
        if (gameObject.GetComponent<Enemy>() != null) gameObject.GetComponent<Enemy>().DoBeforeDestroy();
        Destroy(this.gameObject);
    }
}