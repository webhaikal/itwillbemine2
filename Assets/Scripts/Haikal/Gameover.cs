using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Analytics;

public class Gameover : MonoBehaviour
{
    public bool isWin = false;
    public Text text;
    public float timeBeforeEnter = 3.0f;

    // Update is called once per frame
    void Update()
    {
        if (!isWin)
        {
            //Analytics
            AnalyticsEvent.LevelFail("Game",1,new Dictionary<string, object>()
            {
                { "time_to_complete", FindObjectOfType<GameTimer>().timeLeft }
            });

            text.text = "Press any key to return to main menu.";
            if (Input.anyKeyDown)
            {
                Time.timeScale = 1;
                Singleton.LoadScene(Scene.Menu);
            }
        }
        else
        {
            //Analytics
            AnalyticsEvent.LevelComplete("Game", 1, new Dictionary<string, object>()
            {
                { "time_to_complete", FindObjectOfType<GameTimer>().timeLeft },
                { "lives_left", FindObjectOfType<GameManager>().I_playerStats.totalLives }
            });

            text.text = "Press enter to continue or escape to return to main menu.";
            if (Input.GetKeyDown(KeyCode.Return))
            {
                Singleton.instance.selectedLevel += 1;
                Singleton.instance.OnSceneChange(Scene.GameView);
                SceneManager.LoadScene(1);
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                Time.timeScale = 1;
                Singleton.LoadScene(Scene.Menu);
            }

        }

    }

    string FormatSeconds(float elapsed)
    {
        int d = (int)(elapsed * 100.0f);
        int seconds = (d % (60 * 100)) / 100;
        return String.Format("{0:00}", seconds);
    }
}
