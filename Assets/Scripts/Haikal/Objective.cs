using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Objective : MonoBehaviour
{

    public string objectiveName;
    public string objectiveDesc;
    public bool isStarted = false;
    public bool isCompleted = false;
    public bool isExited = false;

    public bool isMain = false;
    public bool isExit = false;

    public Transform cantLeaveText;
    public Transform winPanel;

    public Transform target;
    public GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!GameManager.playerMovement.alive) return;
        target = collision.transform;

        if (isMain)
        {

            target.GetComponent<PlayerController>().PickupItem(this);
            gameManager.I_playerMovement.isCompleted = true;

            //Debug.Log("objective " + objectiveName + " completed");
        }
        else if (this.transform.CompareTag("additional"))
        {
            // Check if additional objective
        }
        else if (isExit && !target.transform.CompareTag("PlayerShadow"))
        {
            if (!gameManager.I_playerMovement.isCompleted) GameManager.playerMovement.speechBubble.Say("I'm not leaving without it!");
            else
            {
                GameManager.playerMovement.speechBubble.Say("Mine!");
                gameManager.winPanel.gameObject.SetActive(true);

            }
            isExited = true;
        }

    }
}
