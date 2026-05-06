using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEditorCamera : MonoBehaviour {

    // STATIC VARIABLES

    public static Vector2 mousePosition;

    [Header("Positioning")]

    public float z;
    public float moveSpeed;
    public Vector2 position;

    // PRIVATE VARIABLES

    Transform _transform;
    Camera _camera;

	void Start () {

        if (_camera == null) _camera = GetComponent<Camera>();
        mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);

        if (_transform == null) _transform = GetComponent<Transform>();
        position = transform.position;
        _transform.position = new Vector3(position.x,position.y,z);

    }

    void Update () {

        mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);

        float dt = Time.deltaTime;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        position += new Vector2(h,v).normalized * dt * moveSpeed;

        _transform.position = new Vector3(position.x,position.y,z);

        float zI = _camera.orthographicSize + -Input.GetAxis("Mouse ScrollWheel") * 10f;
        zI = Mathf.Clamp(zI, 5.0f, 20.0f);
        _camera.orthographicSize = zI;
    }
}