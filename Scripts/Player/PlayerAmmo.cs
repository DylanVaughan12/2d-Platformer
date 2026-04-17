using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAmmo : MonoBehaviour, iIncreaseAmmo
{
    [SerializeField] public float maxAmmo = 30f;

    private float currentAmmo;

    private void Start()
    {
        currentAmmo = maxAmmo;
    }

    public void GiveAmmo(float ammoAmount)
    {
        currentAmmo += ammoAmount;
        if(currentAmmo > maxAmmo)
        {
            currentAmmo = maxAmmo;
        }
    }
    public void RemoveAmmo(float ammoAmount)
    {
        currentAmmo -= ammoAmount;
        if(currentAmmo < 0)
        {
            currentAmmo = 0;
        }
    }
    public float GetAmmoAmount()
    {
        return currentAmmo;
    }
    public float GetMaxAmmoAmount()
    {
        return maxAmmo;
    }
}
