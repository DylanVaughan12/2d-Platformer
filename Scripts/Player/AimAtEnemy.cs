using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AimAtEnemy : MonoBehaviour
{
    private Transform nearestEnemy = null;
    public float rotationSpeed = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        FindNearestEnemy();
        if(nearestEnemy != null)
        {
            AimAtTarget();
        }

    }
    void AimAtTarget()
    {
        // Calculate the direction to the target
        Vector3 direction = nearestEnemy.position - transform.position;
        // Calculate the angle in degrees (for 2D top-down)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // Create the target rotation
        //Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float minDistance = Mathf.Infinity;
        nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }
    }
}
