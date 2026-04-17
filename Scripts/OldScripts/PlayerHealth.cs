using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, iDamageable, iHealable
{
    [SerializeField] private float maxHealth = 3f;
    public GameOverScreen gameOverScreen;

    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void Damage(float damageAmount)
    {
        currentHealth -= damageAmount;

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        iLives playerLives = GetComponent<iLives>();
        playerLives.RemoveLife(1);
        gameObject.SetActive(false);
        gameOverScreen.Setup(playerLives.GetLives()); // Pass the player's score here
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public float ShowHealth()
    {
        return currentHealth;
    }

    public float ShowMaxHealth()
    {
        return maxHealth;
    }
    
    public void SetHealth(float healthAmount)
    {
        currentHealth = healthAmount;
        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}
