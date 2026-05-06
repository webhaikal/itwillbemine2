using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelEditorPopulateLevelPanel : MonoBehaviour {

    public LevelEditor levelEditor;
    public GameObject levelSelectionPrefab;
    public RectTransform master;

    int curCount;

    void Update()
    {
        GameObject go;

        Transform t = GetComponent<Transform>();

        LayoutRebuilder.MarkLayoutForRebuild(master);
        if (levelEditor.sets.Count > 0 && levelEditor.sets.Count != curCount)
        {
            curCount = levelEditor.sets.Count;
            for (int i = 0; i < levelEditor.sets.Count; i++)
            {

                go = Instantiate(levelSelectionPrefab, t);
                go.GetComponent<LevelEditorSelectionButton>().Initialize(i, levelEditor);

            }
        }
    }
}
