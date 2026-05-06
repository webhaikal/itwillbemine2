using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Analytics;

public enum Scene { Menu, GameView }

public class Singleton : MonoBehaviour
{

    public MainMenu _mainMenu;
    public static MainMenu mainMenu;

    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0 && _mainMenu == null)
        {
            _mainMenu = FindObjectOfType<MainMenu>();
            mainMenu = _mainMenu;
        }
    }

    public static void LoadScene(Scene scene)
    {

        switch (scene)
        {

            case Scene.Menu:
                Time.timeScale = 1;
                SceneManager.LoadScene(0);
                break;

            case Scene.GameView:
                mainMenu.NewGame();
                break;

        }

        if (instance != null) instance.OnSceneChange(scene);

    }

    public static Singleton instance;
    public LevelSet[] levels;

    public int selectedLevel;

    void Awake()
    {

        // SINGLETON PATTERN

        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        mainMenu = _mainMenu;

        // PLAYER DATA

        if (SaveLoadManager.LoadLevelData(out levels))
        {
            Debug.Log("Levels found!" + levels.Length);
        }
        else
        {
            Debug.Log("No levels found!");
        }

    }

    public void OnSceneChange(Scene scene)
    {

        Particle.pool.Clear();
        Projectile.pool.Clear();
        Projectile.all.Clear();
        PlayerShadowController.pool.Clear();
        PlayerShadowController.all.Clear();
        BasicEnemyAI.all.Clear();
        BasicEnemyAI.pool.Clear();

    }

}
