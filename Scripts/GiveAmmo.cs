using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveAmmo : MonoBehaviour
{
    public float AmmoAmount = 10f;
    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Gave Player Ammo!");
            iIncreaseAmmo iAmmo = collision.gameObject.GetComponent<iIncreaseAmmo>();
            if (iAmmo != null)
            {
                iAmmo.GiveAmmo(AmmoAmount); // Give the specified amount of ammo to the player
            }
            Destroy(gameObject);
        }
    }
}
