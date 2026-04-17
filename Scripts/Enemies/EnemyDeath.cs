using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    EnemyHealth enemyHealth;
    EnemyMovement enemyMovement;
    private int randomAmmoDropNumber;
    private int randomHealthDropNumber;

    public int ammoDropChance = 10;
    public int randomHealthDropChance = 1;
    SlowMotionManager slowMotionManager;

    public float gloryStunTime = 5f;

    private bool CanGloryKill = false;


    public float GloryKillRange = 2f;
    public GameObject ammoDrop;
    public GameObject healthDrop;

    PlayerMovement playerMovement;
    
    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player"); 
        slowMotionManager = player.GetComponent<SlowMotionManager>();
        playerMovement = player.GetComponent<PlayerMovement>();
        enemyMovement = GetComponent<EnemyMovement>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if(enemyHealth.GetHealth() <= 0)
        {
            CanGloryKill = true;
            enemyMovement.CanAttack = false;
            enemyMovement.CanMove = false;
            StartCoroutine(GloryKillCountdown());
            StartCoroutine(GloryKill());
            playerMovement.SetSpeed(playerMovement.GetSpeed() + 1f);
            randomAmmoDropNumber = Random.Range(1, 101);
            randomHealthDropNumber = Random.Range(1, 101);
            /*if(randomAmmoDropNumber <= ammoDropChance)
            {
                //drop ammo
                Instantiate(ammoDrop, transform.position, Quaternion.identity);
            }
            if(randomHealthDropNumber <= randomHealthDropChance)
            {
                //drop health
                Instantiate(healthDrop, transform.position, Quaternion.identity);
            }*/
        }
    }

    private void Die()
    {
        Instantiate(healthDrop, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private IEnumerator GloryKillCountdown()
    {
        yield return new WaitForSeconds(gloryStunTime);
        CanGloryKill = false;
        Die();
    }

    private IEnumerator GloryKill()
    {
        if(CanGloryKill && UserInput.instance.controls.Kill.Kill.WasPressedThisFrame())
        {
            // Play glory kill animation
            //animator.SetTrigger("GloryKill");
            slowMotionManager.StartSlowMotion();
            yield return new WaitForSeconds(1f); // wait for animation to finish
            Die();
        }
        
    }
}
