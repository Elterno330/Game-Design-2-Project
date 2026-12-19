using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public bool gameOver = false;
    public int numberOfActions = 5;
    public Boolean nightTime = false;
    public GameObject nightPlane;
    public NPCDialog NPCDialog;
    public Player player;
    public EnemyAI enemyAI;
    Vector3 startingPosition = new Vector3(0, 0, 0);
    Quaternion startingRotation;
    public bool choosingSuspect = false;
    public bool scriptedPrototype = false;



    void Start()
    {
        startingPosition = player.transform.position;
        startingRotation = player.transform.rotation;
    }

    public void actionUsed()
    {
        numberOfActions--;
        // The scripted prototype changes days after the interrogation finishes.
        if (scriptedPrototype) return;
        if (numberOfActions <= 0)
        {
            // Handle the case when no actions are left
            Debug.Log("No actions left!");
            nightTransition();
        }
    }

    public void nightTransition()
    {
        nightTime = true;
        player.walkIn3D = false;
        player.dayCamera.enabled = false;
        player.nightCamera.enabled = true;
        enemyAI.activateWerewolf();
    }

    public void dayTransition()
    {
        nightTime = false;
        player.walkIn3D = true;
        player.dayCamera.enabled = true;
        player.nightCamera.enabled = false;
        enemyAI.deactivateWerewolf();
    }

    public void accusation()
    {
        Debug.Log("Accusation made!");
        NPCDialog.dialog.text = "Who do you want to accuse? (1)Daisy,(2)Sebes,(3)Percy,(4)Elara";
        choosingSuspect = true;
    }

    public void checkAccusation(string suspect)
    {
        checkAccusation(suspect, "Sebes");
    }

    public void checkAccusation(string suspect, string werewolf)
    {
        player.accusationMode = false;
        choosingSuspect = false;

        if (suspect == werewolf)
        {
            NPCDialog.dialog.text =
                "You correctly identified " + werewolf + " as the werewolf!";

            Debug.Log("Player wins!");
        }
        else
        {
            NPCDialog.dialog.text =
                "You accused the wrong person!";

            Debug.Log("Player loses!");
        }
        gameOver = true;
    }

    IEnumerator HideNightScreenAfterDelay()
    {
        if(!nightTime)
        {
            player.dayCamera.gameObject.SetActive(true);
            player.nightCamera.gameObject.SetActive(false);
        }
        yield return new WaitForSeconds(3f);
        NPCDialog.dialog.gameObject.SetActive(false);
        nightPlane.SetActive(false);
        if (nightTime)
        {
            player.dayCamera.gameObject.SetActive(false);
            player.nightCamera.gameObject.SetActive(true);
        }

    }

    IEnumerator nightTimeClock()
    {
        yield return new WaitForSeconds(10f);
        dayTransition();
    }
}
