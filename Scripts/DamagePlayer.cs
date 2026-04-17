using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class DamagePlayer : MonoBehaviour
{
    public float damageAmount = 100f;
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
            Debug.Log("Player Damaged!");
            iDamageable iDamageable = collision.gameObject.GetComponent<iDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(damageAmount); // Deal damage to the player
            }
        }
    }
}
