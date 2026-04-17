using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class GiveHealth : MonoBehaviour
{
    public float healAmount = 5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player Healed!");
            iHealable iHealable = collision.gameObject.GetComponent<iHealable>();
            if (iHealable != null)
            {
                iHealable.Heal(healAmount); // Heal the specified amount to the player
            }
            Destroy(gameObject);
        }
    }
}
