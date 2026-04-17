using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LauchPlayer : MonoBehaviour
{
    public float LauchHeight = 50f;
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
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        Rigidbody2D enemyBody = enemy.GetComponent<Rigidbody2D>();

        if (collision.gameObject.CompareTag("Player"))
        {
            body.velocity = new Vector2(body.velocity.x, LauchHeight);
            Debug.Log("Player Launched!");
            
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemyBody.velocity = new Vector2(enemyBody.velocity.x, LauchHeight);
            Debug.Log("Enemy Launched!");
        }
    }
}
