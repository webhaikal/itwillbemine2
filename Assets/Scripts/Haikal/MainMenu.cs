using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour {

    public AnimationCurve loadingCurve;
    public AnimationCurve audioCurve;
    public Image loadingSpriteImage;
    public GameObject menu;
    public GameObject loadingScreen;
    public GameObject loadingText;
    public AudioSource audioSource;

    public float audioMaxVolume;

    private AsyncOperation async;

    public new Camera camera;
    public Transform[] parallax;
    public float[] parallaxValue;

    float lerpValue = 0;
    bool isFinishedLoading = false;
    int scene;

    void Start()
    {

    }

    void Update () {

        Vector2 mousePosition = camera.ScreenToWorldPoint(Input.mousePosition);

        for (int i = 0; i < parallax.Length; i++)
        {
            parallax[i].position = -parallaxValue[i] * mousePosition;
        }

        float cheight = camera.orthographicSize;
        float size = (camera.aspect <= Screen.width / Screen.height ? cheight * camera.aspect : cheight * camera.aspect) * (camera.aspect/1.5f);
        //float size = (camera.aspect <= 1920f / 1080f ? cheight : cheight * camera.aspect) * 2;

        for (int i = 0; i < parallax.Length; i++) {
                parallax[i].localScale = new Vector3(size,size,1) * (1 + parallaxValue[i] + 0.1f);
        } 

        if (audioSource.volume < audioMaxVolume) {
            audioSource.volume += audioCurve.Evaluate((Time.time % audioCurve.length) / 10);
            if (audioSource.volume > audioMaxVolume) audioSource.volume = audioMaxVolume;
        }

        if (async != null)
        {
            menu.SetActive(false);
            loadingSpriteImage.gameObject.SetActive(true);
            loadingText.SetActive(true);
            loadingSpriteImage.transform.localPosition = new Vector3(loadingSpriteImage.transform.localPosition.x, loadingCurve.Evaluate((Time.time % loadingCurve.length) * 5) * 5, loadingSpriteImage.transform.localPosition.z);
            float p = (async.progress + 0.1f);
            lerpValue += Time.deltaTime / 3.0f;
            if (lerpValue > 0.99f)
            {
                if (!isFinishedLoading)
                {
                    async.allowSceneActivation = true;
                    //SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(scene));
                    SceneManager.UnloadSceneAsync(0);
                    isFinishedLoading = true;
                }
            }
        }
    }

    public void NewGame()
    {
        loadingScreen.SetActive(true);
        StartCoroutine(StartNewGame(1));
    }

    public void HowToPlay()
    {

    }

    public void LevelEditor()
    {
        loadingScreen.SetActive(true);
        StartCoroutine(StartNewGame(2));
    }

    public void Exit()
    {
        Application.Quit();
    }

    private IEnumerator StartNewGame(int scene)
    {
        this.scene = scene;
        async = SceneManager.LoadSceneAsync(scene);
        async.allowSceneActivation = false;
        yield return async;
    }
}
