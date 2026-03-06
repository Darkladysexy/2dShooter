using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This class handles updating the Player's Lives display.
/// </summary>
public class LivesDisplay : UIelement
{
    [Tooltip("The text UI to use for Lives display")]
    public Text displayText = null;

    public void DisplayLives()
    {
#if UNITY_EDITOR
        if (displayText == null) Debug.LogWarning("LivesDisplay is missing its Text component!");
#endif

        if (GameManager.instance != null && GameManager.instance.player != null)
        {
            Health playerHealth = GameManager.instance.player.GetComponent<Health>();
            if (playerHealth != null)
            {
                displayText.text = $"Lives: {playerHealth.currentLives}";
            }
        }
    }

    public override void UpdateUI()
    {
        base.UpdateUI();
        DisplayLives();
    }
}