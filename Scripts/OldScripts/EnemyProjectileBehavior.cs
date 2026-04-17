using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectileBehavior : MonoBehaviour
{
    public float Speed = 10f;
    public float Damage = 1f;

    private void Start()
    {
        Destroy(gameObject, 100f); // Destroy the projectile after 5 seconds to prevent clutter
        //int enemyLayer = LayerMask.NameToLayer("Enemy");
        //Physics2D.IgnoreLayerCollision(gameObject.layer, enemyLayer, true);
    }
    // Update is called once per frame
    private void Update()
    {
        transform.position += Speed * Time.deltaTime * transform.right;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy hit the player!");
            iDamageable iDamageable = collision.gameObject.GetComponent<iDamageable>();
            if (iDamageable != null)
            {
                iDamageable.Damage(1f); // Deal 1 damage to the player
            }
        }
        Destroy(gameObject);
    }
}
