using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelEditorSelectionButton : MonoBehaviour {

    public int levelID;
    public Text title;
    public LevelEditor levelEditor;
    public GameObject button;

    public void Initialize(int _levelID, LevelEditor LE)
    {
        levelEditor = LE;
        levelID = _levelID;

        if(levelID == -1)
        {
            button.SetActive(false);
            title.text = "No levels yet!";
        }
        else
        {
            title.text = "Level " + (levelID + 1);
        }
    }

    public void LoadLevel()
    {
        levelEditor.editingSet = levelID;
        levelEditor.Load();
    }
}
