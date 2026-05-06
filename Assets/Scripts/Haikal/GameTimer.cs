using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour {

    public float timeLeft;
    public Text timerText;

    public void Update()
    {
        timeLeft += Time.deltaTime;
        timerText.text = FormatSeconds(timeLeft);
    }

    string FormatSeconds(float elapsed)
    {
        int d = (int)(elapsed * 100.0f);
        int minutes = d / (60 * 100);
        int seconds = (d % (60 * 100)) / 100;
        return String.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
