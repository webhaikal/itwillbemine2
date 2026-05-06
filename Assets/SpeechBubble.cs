using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeechBubble : MonoBehaviour
{
    [Range(0,1)]
    public float followSpeed;

    public Vector2 displacement;
    public TextMesh textMesh;
    public Transform player;
    public Color startColor;
    public float fadeDur;

    public void Say(string _speech)
    {
        StopAllCoroutines();
        StartCoroutine(SayFade(_speech));
    }

    public IEnumerator SayFade(string _speech)
    {
        textMesh.text = _speech;
        textMesh.color = startColor;

        float _progress = 0;
        float _smoothProgress = 0;
        Color _curColor = startColor;
        float _startTime = Time.time;

        while(_progress < 1)
        {
            _progress = Mathf.Lerp(0, 1, (Time.time - _startTime) / fadeDur);
            _smoothProgress = Mathf.SmoothStep(0, 1, _progress);
            _curColor.a = Mathf.Lerp(startColor.a, 0, _smoothProgress);
            textMesh.color = _curColor;
            yield return new WaitForEndOfFrame();
        }
    }

    private void Update()
    {
        this.transform.position = Vector3.Lerp(this.transform.position, (Vector2)player.position + displacement, followSpeed);
    }

}

