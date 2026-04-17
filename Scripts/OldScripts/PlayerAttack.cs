using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform attackTransform;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private LayerMask attackableLayer;
    [SerializeField] private float damageAmount = 1f;
    private RaycastHit2D[] hits;

    public float AttackCooldown = 0.5f;

    private void Awake()
    {
        if (attackTransform == null)
            attackTransform = transform;
    }
    // Update is called once per frame
    private void Update()
    {
        //if (UserInput.instance.controls.Attack.Attack.WasPressedThisFrame())
        //{
            //attack
        //    StartCoroutine(Attack());
        //    Debug.Log("space action completed");
        //}
    }

    private IEnumerator Attack()
    {
        Debug.Log("HIT!");
        for(int i = 0; i < hits.Length; i++)
        {
            iDamageable iDamageable = hits[i].collider.gameObject.GetComponent<iDamageable>();

            if(iDamageable != null)
            {
                iDamageable.Damage(damageAmount);
            }
        }
        yield return new WaitForSeconds(AttackCooldown);
    }

}
