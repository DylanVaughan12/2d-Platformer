using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedUp : MonoBehaviour
{
    public float baseSpeed = 10f;
    PlayerMovement playerMovement;
    public float speedDownTime = 5f;
    private bool startSlowDownTimer = true;
    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        float currSpeed = playerMovement.GetSpeed();
        if(startSlowDownTimer && currSpeed > baseSpeed)
        {
            StartCoroutine(CheckSpeed(currSpeed));
        }
        Debug.Log(playerMovement.GetSpeed());
    }

    private IEnumerator CheckSpeed(float currSpeed)
    {
        startSlowDownTimer = false;
        yield return new WaitForSeconds(speedDownTime);
        if(playerMovement.GetSpeed() == currSpeed)
        {
            playerMovement.SetSpeed(playerMovement.GetSpeed() - 1f);
            Debug.Log("Speed Decreased");
        }
        startSlowDownTimer = true;
        
    }
}
