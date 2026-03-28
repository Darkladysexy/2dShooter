using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chữ nổi bay lên và mờ dần. Support cả UI.Text và TextMeshPro.
/// Gắn vào prefab MissText (world-space text).
/// Tự động chạy khi được Instantiate, tự huỷ sau khi hết thời gian.
/// </summary>
public class FloatingText : MonoBehaviour
{
    [SerializeField] private float m_riseSpeed = 2f;
    [SerializeField] private float m_lifetime  = 0.8f;

    private void Start() => StartCoroutine(AnimateAndDestroy());

    private IEnumerator AnimateAndDestroy()
    {
        // Hỗ trợ cả UI.Text và TextMeshPro
        var uiText = GetComponent<Text>();
        var tmpText = GetComponent<TMPro.TextMeshProUGUI>();

        Color startColor = Color.white;

        if (uiText != null)
            startColor = uiText.color;
        else if (tmpText != null)
            startColor = tmpText.color;

        float elapsed = 0f;

        while (elapsed < m_lifetime)
        {
            elapsed += Time.deltaTime;
            transform.position += Vector3.up * m_riseSpeed * Time.deltaTime;

            // Fade alpha
            Color newColor = new Color(startColor.r, startColor.g, startColor.b, 1f - (elapsed / m_lifetime));

            if (uiText != null)
                uiText.color = newColor;
            else if (tmpText != null)
                tmpText.color = newColor;

            yield return null;
        }

        Destroy(gameObject);
    }
}
