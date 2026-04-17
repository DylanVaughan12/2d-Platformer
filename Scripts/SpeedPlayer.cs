using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPlayer : MonoBehaviour
{
    public float SpeedIncrease = 50f;
    PlayerMovement playerMovement;
    private float originalSpeed;
    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerMovement = player.GetComponent<PlayerMovement>();
        originalSpeed = playerMovement.GetSpeed();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        

        if (collision.gameObject.CompareTag("Player"))
        {
            playerMovement.SetSpeed(SpeedIncrease);
            
        }
        else
        {
            playerMovement.SetSpeed(originalSpeed);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerMovement.SetSpeed(originalSpeed);
        }
    }
}

