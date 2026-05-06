using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour {

    private GameManager gameManager;
    public float playerHealth = 100f;
    public int totalLives = 3;
    public Text livesText;

    private float initialPlayerHealth;
    private int initialTotalLives;

    public AudioClip hitAudioClip;
    public float hitVolume;
    public GameObject audioClipPlayerPrefab;

    public void Start () {

        gameManager = FindObjectOfType<GameManager>();
        livesText.text = totalLives.ToString();

        initialPlayerHealth = playerHealth;
        initialTotalLives = totalLives;
    }

    public void ResetStats()
    {
        playerHealth = initialPlayerHealth;
        //totalLives = initialTotalLives;
    }

    /// <summary>
    /// Should remove 1 live and add 1 to total tries
    /// </summary>
    public void RemoveLive()
    {
        totalLives -= 1;
        livesText.text = totalLives.ToString();
    }

    public void DamagePlayer (float damage) {

        playerHealth -= damage;
        AudioClipPlayer.Play(hitAudioClip,Random.Range(0.9f,1.1f),hitVolume,GameManager.playerMovement.position,audioClipPlayerPrefab);
        if (playerHealth <= 0) GameManager.playerMovement.Kill();

    }

    /*
    public void Die()
    {
        //StartCoroutine(GameManager.playerMovement.Die());
        GameManager.playerMovement.Kill();
        hasDied = true;
    }
    */
}
