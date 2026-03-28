using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Class which manages the game - Refactored by The Apex Architect
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;
    private const string k_checkpointKey = "checkpoint";

    [Tooltip("The UIManager component which manages the current scene's UI")]
    public UIManager uiManager = null;

    [Tooltip("The player gameobject")]
    public GameObject player = null;

    [Header("Scores")]
    [SerializeField] private int gameManagerScore = 0;

    public static int score
    {
        get { return instance.gameManagerScore; }
        set { instance.gameManagerScore = value; }
    }

    public int highScore = 0;

    [Header("Game Progress / Victory Settings")]
    public bool gameIsWinnable = true;
    public int enemiesToDefeat = 10;
    private int enemiesDefeated = 0;

    public bool printDebugOfWinnableStatus = true;

    [Header("Page Indexes")]
    [Tooltip("Page index in the UIManager to go to on winning the WHOLE GAME (Level 3)")]
    public int gameVictoryPageIndex = 0;
    [Tooltip("Page index to go to when clearing a single level (Not the final one)")]
    public int levelCompletePageIndex = 3;

    public GameObject victoryEffect;
    private int numberOfEnemiesFoundAtStart;

    private void Awake()
    {
        if (instance == null) instance = this;
        else DestroyImmediate(this);
    }

    private void Start() => HandleStartUp();

    void HandleStartUp()
    {
        if (PlayerPrefs.HasKey("highscore")) highScore = PlayerPrefs.GetInt("highscore");
        if (PlayerPrefs.HasKey("score")) score = PlayerPrefs.GetInt("score");
        UpdateUIElements();

        if (printDebugOfWinnableStatus) FigureOutHowManyEnemiesExist();
    }

    private void FigureOutHowManyEnemiesExist()
    {
        List<EnemySpawner> enemySpawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None).ToList();
        List<Enemy> staticEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None).ToList();

        int numberOfInfiniteSpawners = 0;
        int enemiesFromSpawners = 0;
        int enemiesFromStatic = staticEnemies.Count;

        foreach (EnemySpawner enemySpawner in enemySpawners)
        {
            if (enemySpawner.spawnInfinite) numberOfInfiniteSpawners += 1;
            else enemiesFromSpawners += enemySpawner.maxSpawn;
        }
        numberOfEnemiesFoundAtStart = enemiesFromSpawners + enemiesFromStatic;
    }

    public void IncrementEnemiesDefeated()
    {
        enemiesDefeated++;
        if (enemiesDefeated >= enemiesToDefeat && gameIsWinnable)
        {
            LevelCleared();
        }
    }

    private void OnApplicationQuit()
    {
        SaveHighScore();
        ResetScore();
    }

    public static void AddScore(int scoreAmount)
    {
        score += scoreAmount;
        if (score > instance.highScore) SaveHighScore();
        UpdateUIElements();
    }

    public static void ResetScore()
    {
        PlayerPrefs.SetInt("score", 0);
        score = 0;
    }

    public static void SaveHighScore()
    {
        if (score > instance.highScore)
        {
            PlayerPrefs.SetInt("highscore", score);
            instance.highScore = score;
        }
        UpdateUIElements();
    }

    public static void ResetHighScore()
    {
        PlayerPrefs.SetInt("highscore", 0);
        if (instance != null) instance.highScore = 0;
        UpdateUIElements();
    }

    public static void ResetCheckpoint()
    {
        PlayerPrefs.SetInt("checkpoint", 0);
    }

    public static void UpdateUIElements()
    {
        if (instance != null && instance.uiManager != null)
        {
            instance.uiManager.UpdateUI();
        }
    }

    public void LevelCleared()
    {
        PlayerPrefs.SetInt("score", score);
        // Lưu màn tiếp theo làm checkpoint (không lưu nếu đây là màn cuối cùng)
        int clearedIndex = SceneManager.GetActiveScene().buildIndex;
        if (clearedIndex < SceneManager.sceneCountInBuildSettings - 1)
            PlayerPrefs.SetInt(k_checkpointKey, clearedIndex + 1);
        if (uiManager != null)
        {
            player.SetActive(false);
            uiManager.allowPause = false;

            // Level Flow
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int totalScenes = SceneManager.sceneCountInBuildSettings;

            if (currentSceneIndex >= totalScenes - 1)
            {
                uiManager.GoToPage(gameVictoryPageIndex); 
                if (victoryEffect != null)
                    Instantiate(victoryEffect, transform.position, transform.rotation, null);
            }
            else
            {
                uiManager.GoToPage(levelCompletePageIndex);
            }
        }
    }

    [Header("Game Over Settings:")]
    public int gameOverPageIndex = 0;
    public GameObject gameOverEffect;

    [HideInInspector]
    public bool gameIsOver = false;

    public void GameOver()
    {
        gameIsOver = true;
        if (gameOverEffect != null) Instantiate(gameOverEffect, transform.position, transform.rotation, null);
        if (uiManager != null)
        {
            uiManager.allowPause = false;
            uiManager.GoToPage(gameOverPageIndex);
        }
    }
}