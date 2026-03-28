using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A class to make projectiles move
/// </summary>
public class Projectile : MonoBehaviour
{
    [Tooltip("The distance this projectile will move each second.")]
    public float projectileSpeed = 3.0f;

    [Header("Obstacle Collision")]
    [Tooltip("Effect to spawn when hitting obstacles")]
    public GameObject obstacleHitEffect = null;

    /// <summary>
    /// Description:
    /// Standard Unity function called once per frame
    /// Inputs: 
    /// none
    /// Returns: 
    /// void (no return)
    /// </summary>
    private void Update()
    {
        MoveProjectile();
    }

    /// <summary>
    /// Description:
    /// Move the projectile in the direction it is heading
    /// Inputs: 
    /// none
    /// Returns: 
    /// void (no return)
    /// </summary>
    private void MoveProjectile()
    {
        // Use Rigidbody2D velocity for proper collision detection (prevents tunneling)
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.up * projectileSpeed;
        }
        else
        {
            // Fallback if no rigidbody
            transform.position = transform.position + transform.up * projectileSpeed * Time.deltaTime;
        }
    }

    /// <summary>
    /// Description:
    /// Handles collision with obstacles based on layer
    /// Inputs:
    /// Collider2D other
    /// Returns:
    /// void (no return)
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check for obstacles (multiple types)
        bool isObstacle = other.gameObject.layer == LayerMask.NameToLayer("ObstacleBarrier") ||
                         (other.gameObject.layer == 0 && other.name.Contains("Asteroid")) ||
                         other.name.ToLower().Contains("obstacle");

        if (isObstacle)
        {
            int penetratingLayer = LayerMask.NameToLayer("PenetratingProjectile");
            bool isPenetratingProjectile = (penetratingLayer != -1) && (gameObject.layer == penetratingLayer);

            // If this is NOT a penetrating projectile, destroy it
            if (!isPenetratingProjectile)
            {
                if (obstacleHitEffect != null)
                    Instantiate(obstacleHitEffect, transform.position, transform.rotation);

                Destroy(gameObject);
            }
        }
    }
}