using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    public float detectionRange = 10f;
    public Animator animator;
    private bool canShoot = true;
    public ProjectileBehavior projectileBehavior;
    public Transform LaunchOffset;
    public float ShootDelay = 0.5f;
    public float projectileSpawnDistance = 0.8f;
    private Transform enemy;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject enemyObject = GameObject.FindGameObjectWithTag("Enemy");
        if (enemyObject != null)
        {
            enemy = enemyObject.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {

        if(UserInput.instance.controls.Fire.Fire.IsPressed() && canShoot)
        {
            StartCoroutine(Shoot());
        }
    }

    private IEnumerator Shoot()
    {
        canShoot = false;
        iIncreaseAmmo iAmmo = GetComponent<iIncreaseAmmo>();
        animator.SetBool("is_shooting", true);
        if(iAmmo.GetAmmoAmount() > 0)
        {
            Instantiate(projectileBehavior, LaunchOffset.position + LaunchOffset.right * projectileSpawnDistance, LaunchOffset.rotation);
            iAmmo.RemoveAmmo(1);
            canShoot = false;
        }
        yield return new WaitForSeconds(ShootDelay);
        animator.SetBool("is_shooting", false);
        canShoot = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
