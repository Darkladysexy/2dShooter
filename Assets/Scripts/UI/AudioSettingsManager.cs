using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý âm lượng tổng thể và chế độ toàn màn hình.
/// Lưu cài đặt vào PlayerPrefs và áp dụng ngay khi Awake.
/// Gắn vào: child object của SettingsPage trong MainMenu.prefab.
/// Inspector: gán m_volumeSlider và m_fullscreenToggle.
/// </summary>
public class AudioSettingsManager : MonoBehaviour
{
    private const string k_masterVol  = "MasterVolume";
    private const string k_fullscreen = "Fullscreen";

    [Header("UI References")]
    [SerializeField] private Slider m_volumeSlider;
    [SerializeField] private Toggle m_fullscreenToggle;

    private void Awake() => LoadAndApply();

    private void Start()
    {
        // Auto-wire listeners to slider/toggle
        if (m_volumeSlider != null)
            m_volumeSlider.onValueChanged.AddListener(SetVolume);

        if (m_fullscreenToggle != null)
            m_fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    private void LoadAndApply()
    {
        float vol  = PlayerPrefs.GetFloat(k_masterVol, 0.75f);
        bool  full = PlayerPrefs.GetInt(k_fullscreen,  1) == 1;

        AudioListener.volume = vol;
        Screen.fullScreen    = full;

        if (m_volumeSlider     != null) m_volumeSlider.value    = vol;
        if (m_fullscreenToggle != null) m_fullscreenToggle.isOn = full;
    }

    /// <summary>Lấy giá trị âm lượng hiện tại.</summary>
    public float GetMasterVolume() => AudioListener.volume;

    /// <summary>Lấy trạng thái toàn màn hình hiện tại.</summary>
    public bool GetFullscreenStatus() => Screen.fullScreen;

    /// <summary>Gắn vào Slider.OnValueChanged trong Inspector.</summary>
    public void SetVolume(float v)
    {
        PlayerPrefs.SetFloat(k_masterVol, v);
        AudioListener.volume = v;
    }

    /// <summary>Gắn vào Toggle.OnValueChanged trong Inspector.</summary>
    public void SetFullscreen(bool b)
    {
        PlayerPrefs.SetInt(k_fullscreen, b ? 1 : 0);
        Screen.fullScreen = b;
    }
}
