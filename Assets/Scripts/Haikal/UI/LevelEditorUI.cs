using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LevelEditorUI : MonoBehaviour {

    public Camera myCam;
    public LevelEditor levelEditor;

    [Header("UI Refs")]
    public RectTransform helpPanel;
    public RectTransform levelPanel;
    public Text zoomLevelText;

    bool isHelpActive = false;
    bool isLevelActive = false;

    Vector2 helpPanelOriginalPos;
    Vector2 levelPanelOriginalPos;

    void Update()
    {
        CheckHelp();
        GetLevels();

        zoomLevelText.text = "Zoom Out: "+GetZoomLevel().ToString()+"%";
    }

    void GetLevels(bool reset = false)
    {
        if (reset)
        {
            isLevelActive = false;
            levelPanel.gameObject.SetActive(true);
            levelPanel.DOAnchorPos(new Vector2(-250, 225), 1);
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            isLevelActive = !isLevelActive;
            CheckHelp(true);
        }

        if (isLevelActive)
        {
            levelPanel.gameObject.SetActive(true);
            levelPanelOriginalPos = levelPanel.anchoredPosition;
            levelPanel.DOAnchorPos(new Vector2(250, 225), 1);
        }
        else if (levelPanel.gameObject.activeSelf && !isLevelActive)
        {
            levelPanel.gameObject.SetActive(true);
            levelPanel.DOAnchorPos(new Vector2(-250, 225), 1);
        }
    }

    void CheckHelp(bool reset = false)
    {
        if (reset)
        {
            isHelpActive = false;
            helpPanel.gameObject.SetActive(true);
            helpPanel.DOAnchorPos(new Vector2(-250, 225), 1);
        }

        if (Input.GetKeyDown(KeyCode.F1))
        {
            isHelpActive = !isHelpActive;
            GetLevels(true);
        }

        if (isHelpActive)
        {
            helpPanel.gameObject.SetActive(true);
            helpPanelOriginalPos = helpPanel.anchoredPosition;
            helpPanel.DOAnchorPos(new Vector2(250, 225),1);
        }else if (helpPanel.gameObject.activeSelf && !isHelpActive)
        {
            helpPanel.gameObject.SetActive(true);
            helpPanel.DOAnchorPos(new Vector2(-250, 225), 1);
        }
    }

    int GetZoomLevel()
    {
        float z = myCam.orthographicSize;

        float a = (z-5) / 15;
        a = a * 100;

        return Mathf.RoundToInt(a);
    }
}
