using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Analytics;

public class GameManager : MonoBehaviour {

    [Header("UI")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public Text pickupText;
    public Text itWillBeMine;

    [Header("References")]
    public PlayerHistoryManager I_playerHistoryManager;
    public PlayerStats I_playerStats;
    public  PlayerController I_playerMovement;
    public Pathfinder I_pathfinder;
    public static PlayerHistoryManager playerHistoryManager;
    public static PlayerStats playerStats;
    public static PlayerController playerMovement;
    public static Pathfinder pathfinder;

    private bool isPaused = false;
    public bool itWillBeMineBool = false;
    float time = 3f;

    void Awake()
    {
        Time.timeScale = 1;
        isPaused = false;
        playerHistoryManager = I_playerHistoryManager;
        playerStats = I_playerStats;
        playerMovement = I_playerMovement;
        pathfinder = I_pathfinder;
    }

    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // PAUSE
            PauseGame();
        }

        if(itWillBeMineBool && time > 0)
        {
            time -= Time.deltaTime;
        }
        else
        {
            itWillBeMineBool = false;
            itWillBeMine.gameObject.SetActive(false);
        }
    }

    public void NewGame()
    {
        //Debug.Log("Starting new game");

       /* if(playerStats.totalLives >= 0)
        {
            SoftResetStage();
        }
        else
        {
            //Debug.Log("out of lives");
            //SceneManager.LoadScene(0);
            StartCoroutine(CompleteResetStage());
        }

        itWillBeMineBool = true;
        itWillBeMine.gameObject.SetActive(true);
        itWillBeMine.GetComponent<Typewriter>().StartTypewriter();*/
    }

    public IEnumerator CompleteResetStage()
    {
        gameOverPanel.SetActive(true);
        playerHistoryManager.ResetAllHistory();
        while (true)
        {
            if (Input.GetKey(KeyCode.Return)) SoftResetStage();
            else ExitToMainMenu();

            yield return new WaitForEndOfFrame();
        }
    }

    public void SoftResetStage()
    {
        Projectile.PoolAll();
        BasicEnemyAI.PoolAll();
        playerMovement.ResetPlayer();
        playerStats.RemoveLive();
        pathfinder.testMapGenerator.SpawnEnemies();
        GameManager.playerHistoryManager.StartNewPlaythrough();
    }

    public void PauseGame()
    {
        if (isPaused)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1;
            isPaused = false;
        }
        else
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0;
            isPaused = true;
        }
    }

    public void ExitToMainMenu()
    {
        //Analytics
        AnalyticsEvent.LevelQuit("Game", 1, new Dictionary<string, object>()
            {
                { "time_to_complete", FindObjectOfType<GameTimer>().timeLeft },
                { "lives_left", FindObjectOfType<GameManager>().I_playerStats.totalLives }
            });
        Singleton.LoadScene(Scene.Menu);
    }
}
