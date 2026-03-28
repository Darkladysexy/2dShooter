using UnityEngine;

/// <summary>
/// Vật phẩm nhặt để tăng điểm. Khi player chạm vào sẽ cộng điểm, hiện hiệu ứng rồi tự xoá.
/// Gắn vào: ScorePickupItem prefab.
/// Yêu cầu: CircleCollider2D với Is Trigger = true.
/// </summary>
public class ScorePickup : MonoBehaviour
{
    [SerializeField] private int m_scoreBonus = 10;
    [SerializeField] private GameObject m_pickupEffect;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (GameManager.instance != null && !GameManager.instance.gameIsOver)
        {
            GameManager.AddScore(m_scoreBonus);
        }

        if (m_pickupEffect != null)
        {
            Instantiate(m_pickupEffect, transform.position, Quaternion.identity, null);
        }

        Destroy(gameObject);
    }
}
