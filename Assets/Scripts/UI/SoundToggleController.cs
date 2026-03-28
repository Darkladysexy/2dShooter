using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý Sound Toggle Button - bật/tắt âm thanh với 2 sprites.
/// Gắn vào SoundToggleButton trong MainMenu.
/// Tự động wire listener và đổi sprite + setting khi click.
/// </summary>
public class SoundToggleController : MonoBehaviour
{
    private const string k_masterVol = "MasterVolume";
    private const string k_isMuted = "IsMuted";

    [Header("Sprites")]
    [SerializeField] private Sprite m_soundOnSprite;  // Sprite khi bật âm
    [SerializeField] private Sprite m_soundOffSprite; // Sprite khi tắt âm

    private Button m_button;
    private Image m_buttonImage;

    private bool m_isMuted = false;
    private float m_savedVolume = 0.75f;

    private void Start()
    {
        m_button = GetComponent<Button>();
        m_buttonImage = GetComponent<Image>();

        // Load trạng thái muted từ PlayerPrefs
        m_isMuted = PlayerPrefs.GetInt(k_isMuted, 0) == 1;
        m_savedVolume = PlayerPrefs.GetFloat(k_masterVol, 0.75f);

        // Wire button click
        if (m_button != null)
            m_button.onClick.AddListener(ToggleSound);

        // Cập nhật UI hiển thị trạng thái hiện tại
        UpdateButtonDisplay();

        // Áp dụng trạng thái muted nếu cần
        if (m_isMuted)
            AudioListener.volume = 0f;
    }

    /// <summary>
    /// Bật/tắt âm thanh khi user click button.
    /// Đổi sprite + lưu trạng thái vào PlayerPrefs.
    /// </summary>
    public void ToggleSound()
    {
        m_isMuted = !m_isMuted;

        if (m_isMuted)
        {
            // Lưu với lượng âm trước để restore sau
            m_savedVolume = AudioListener.volume > 0 ? AudioListener.volume : 0.75f;
            AudioListener.volume = 0f;
        }
        else
        {
            AudioListener.volume = m_savedVolume;
        }

        // Lưu trạng thái vào PlayerPrefs
        PlayerPrefs.SetInt(k_isMuted, m_isMuted ? 1 : 0);
        PlayerPrefs.SetFloat(k_masterVol, AudioListener.volume);

        UpdateButtonDisplay();
    }

    /// <summary>
    /// Cập nhật sprite button theo trạng thái muted.
    /// Hiển thị sprite tắt (muted) hoặc sprite bật (unmuted).
    /// </summary>
    private void UpdateButtonDisplay()
    {
        if (m_buttonImage != null)
        {
            if (m_isMuted)
            {
                m_buttonImage.sprite = m_soundOffSprite;
            }
            else
            {
                m_buttonImage.sprite = m_soundOnSprite;
            }
        }
    }
}

