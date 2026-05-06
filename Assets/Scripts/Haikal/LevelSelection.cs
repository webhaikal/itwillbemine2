using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour {

    public Singleton singleton;
    public GameObject levelSelectionPrefab;

    void Start () {

        singleton = Singleton.instance;

        GameObject go;

        Transform t = GetComponent<Transform>();

        if(singleton.levels.Length > 0)
        {
            for (int i = 0; i < singleton.levels.Length; i++)
            {

                go = Instantiate(levelSelectionPrefab, t);
                go.GetComponent<LevelSelectionButton>().Initialize(i);

            }
        }


    }

}
