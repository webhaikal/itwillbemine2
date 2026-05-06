using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelEditorCursor : MonoBehaviour {

    new SpriteRenderer renderer;
    new Transform transform;
    TextMeshPro textMesh;

    public void Initialize (Vector2 position, Sprite sprite, Color color, string text) {

        if (transform == null) transform = GetComponent<Transform>();
        transform.position = position;

        if (renderer == null) renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.enabled = true;

        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshPro>();
        textMesh.text = text;
        textMesh.enabled = true;

	}
	
    public void SetPosition (Vector2 position) {

        transform.position = position;

    }

    public void SetAppearance (Sprite sprite, Color color, string text) {

        renderer.sprite = sprite;
        renderer.color = color;

        textMesh.text = text;

    }

}
