using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelEditorDisplay : MonoBehaviour {

    [Header("Pooling")]
    public static List<LevelEditorDisplay> pool = new List<LevelEditorDisplay>();
    public bool inPool;

    public static LevelEditorDisplay GetFromPool (GameObject fallback) {

        LevelEditorDisplay result;

        if (pool.Count > 0) {
            result = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
        } else {
            result = Instantiate(fallback).GetComponent<LevelEditorDisplay>();
        }

        return result;

    }

    new SpriteRenderer renderer;
    new Transform transform;

    public void Initialize (Vector2 position, EditorObjectDescription desc, float angle) {
		
        inPool = false;

        if (transform == null) transform = GetComponent<Transform>();
        transform.position = position;
        transform.localScale = new Vector3(desc.scale.x,desc.scale.y,1f);
        transform.eulerAngles = new Vector3(0,0,angle);

        if (renderer == null) renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = desc.sprite;
        renderer.color = desc.color;
        renderer.sortingOrder = 0;
        renderer.enabled = true;

	}

    public void Initialize (Vector2 start, Vector2 end, Sprite sprite, Color color, float width) {

        inPool = false;

        if (transform == null) transform = GetComponent<Transform>();
        transform.position = (start + end) / 2f;

        Vector2 delta = end - start;

        transform.localScale = new Vector3(delta.magnitude,width,1f);
        transform.eulerAngles = new Vector3(0,0,Mathf.Rad2Deg * Mathf.Atan2(delta.y,delta.x));

        if (renderer == null) renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = -1;
        renderer.enabled = true;

    }

    public void Pool () {

        if (inPool) return;

        inPool = true;
        renderer.enabled = false;
        pool.Add(this);

    }

}
