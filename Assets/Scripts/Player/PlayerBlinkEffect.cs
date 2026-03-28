using UnityEngine;

/// <summary>
/// Nhấp nháy sprite của player trong thời gian bất tử sau khi bị trúng đòn.
/// Gắn vào: Player prefab.
/// </summary>
public class PlayerBlinkEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_spriteRenderer;
    [SerializeField] private Health m_health;
    [SerializeField] private float m_blinkInterval = 0.1f;
    [SerializeField] private float m_blinkMinAlpha = 0.15f;

    private Color m_originalColor;

    private void Start()
    {
        if (m_spriteRenderer == null) m_spriteRenderer = GetComponent<SpriteRenderer>();
        if (m_health == null) m_health = GetComponent<Health>();
        if (m_spriteRenderer != null) m_originalColor = m_spriteRenderer.color;
    }

    private void Update()
    {
        if (m_health == null || m_spriteRenderer == null) return;

        if (m_health.IsInvincible)
        {
            float t = Mathf.PingPong(Time.time / m_blinkInterval, 1f);
            var color = m_originalColor;
            color.a = Mathf.Lerp(m_blinkMinAlpha, 1f, t);
            m_spriteRenderer.color = color;
        }
        else
        {
            m_spriteRenderer.color = m_originalColor;
        }
    }
}
