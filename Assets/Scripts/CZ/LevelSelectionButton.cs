using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Analytics;

public class LevelSelectionButton : MonoBehaviour, IPointerClickHandler {

    public int levelID;
    TextMeshProUGUI textMesh;

    public void Initialize (int _levelID) {

        levelID = _levelID;

        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshProUGUI>();
        textMesh.text = "Level " + (_levelID + 1);

    }

    public void OnPointerClick (PointerEventData pointerEventData) {

        //Analytics
        AnalyticsEvent.LevelStart("Game", 1, new Dictionary<string, object>()
        {
            { "selected_level", levelID+1 },
        });

        Singleton.instance.selectedLevel = levelID;
        Singleton.LoadScene(Scene.GameView);

    }
}