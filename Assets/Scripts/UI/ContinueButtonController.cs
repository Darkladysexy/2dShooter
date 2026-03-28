using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý Continue button - hiện/ẩn tựa theo checkpoint.
/// Gắn vào: Continue button object hoặc parent.
/// Gán m_continueButton vào Continue button trong Inspector.
/// </summary>
public class ContinueButtonController : UIelement
{
    private const string k_checkpointKey = "checkpoint";

    [SerializeField] private Button m_continueButton;

    private void Start()
    {
        // Auto-find nếu ko wire
        if (m_continueButton == null)
        {
            m_continueButton = GetComponent<Button>();
            if (m_continueButton == null)
                m_continueButton = GetComponentInChildren<Button>();
        }
    }

    public override void UpdateUI()
    {
        base.UpdateUI();
        if (m_continueButton == null)
            return;

        // Always show button, but disable interaction if no checkpoint
        m_continueButton.gameObject.SetActive(true);

        // Disable button click if no checkpoint exists
        bool hasCheckpoint = PlayerPrefs.GetInt(k_checkpointKey, 0) > 0;
        m_continueButton.interactable = hasCheckpoint;
    }

    /// <summary>Wire vào OnClick của nút Continue.</summary>
    public void ContinueGame()
    {
        int ckpt = PlayerPrefs.GetInt(k_checkpointKey, 0);
        if (ckpt > 0)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ckpt);
        }
    }
}
