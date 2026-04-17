using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLives : MonoBehaviour, iLives
{
    public int maxLives = 3;
    private int currentLives;
    iHealable iHeal;
    public float RespawnHealthAmount = 10f;
    [SerializeField] private GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        currentLives = maxLives;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RemoveLife(int lifeAmount)
    {
        currentLives -= lifeAmount;
        Debug.Log("Player lost a life!");
    }

    public void AddLife(int lifeAmount)
    {
        currentLives += lifeAmount;
        Debug.Log("Player gained a life!");
    }

    public int GetLives()
    {
        return currentLives;
    }

    public void Respawn()
    {
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        iHeal = player.GetComponent<iHealable>();
        iHeal.SetHealth(RespawnHealthAmount);
        gameObject.transform.position = new Vector3(playerMovement.previousPlayerPositionX, playerMovement.previousPlayerPositionY, playerMovement.previousPlayerPositionZ); // Reset position to origin or any spawn point
        gameObject.SetActive(true);
        Debug.Log("Player Respawned!");
    }
}
