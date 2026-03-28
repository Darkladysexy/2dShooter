using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Xoá điểm và checkpoint trước khi bắt đầu game mới.
/// Thay thế LevelLoadButton trên nút "Chơi Mới" / "Play".
/// Gắn vào: bất kỳ management object nào trong MainMenu scene.
/// </summary>
public class NewGameStarter : MonoBehaviour
{
    [SerializeField] private string m_firstLevelName = "Level1";

    /// <summary>Gắn vào OnClick của nút Play / Chơi Mới.</summary>
    public void StartNewGame()
    {
        GameManager.ResetScore();
        GameManager.ResetCheckpoint();
        Time.timeScale = 1f;
        SceneManager.LoadScene(m_firstLevelName);
    }
}
