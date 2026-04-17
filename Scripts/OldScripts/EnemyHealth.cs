using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, iDamageable
{
    [SerializeField] private float maxHealth = 3f;

    

    private float currentHealth;

    //public Animator animator;


    private void Start()
    {
        currentHealth = maxHealth;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
    }

    public void Damage(float damageAmount)
    {
        currentHealth -= damageAmount;
        //animator.SetBool("isHit", true);
        //StartCoroutine(ResetHitAnimation());

    }

    public float GetHealth()
    {
        return currentHealth;
    }

    private IEnumerator ResetHitAnimation()
    {
        yield return new WaitForSeconds(0.2f);
        //animator.SetBool("isHit", false);
    }

    
}