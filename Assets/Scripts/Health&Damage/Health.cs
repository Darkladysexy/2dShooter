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

    [Header("Lives settings")]
    public bool useLives = false;
    public int currentLives = 3;
    public int maximumLives = 5;

    void Start()
    {
        SetRespawnPoint(transform.position);
    }

    void Update()
    {
        InvincibilityCheck();
    }

    private float timeToBecomeDamagableAgain = 0;
    private bool isInvincableFromDamage = false;

    private void InvincibilityCheck()
    {
        if (timeToBecomeDamagableAgain <= Time.time)
        {
            isInvincableFromDamage = false;
        }
    }

    private Vector3 respawnPosition;
    public void SetRespawnPoint(Vector3 newRespawnPosition)
    {
        respawnPosition = newRespawnPosition;
    }

    void Respawn()
    {
        transform.position = respawnPosition;
        currentHealth = defaultHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isInvincableFromDamage || isAlwaysInvincible) return;

        if (hitEffect != null) Instantiate(hitEffect, transform.position, transform.rotation, null);

        timeToBecomeDamagableAgain = Time.time + invincibilityTime;
        isInvincableFromDamage = true;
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