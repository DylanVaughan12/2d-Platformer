using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface iHealable
{
    public void Heal(float healAmount);
    public float ShowHealth();
    public float ShowMaxHealth();
    public void SetHealth(float healthAmount);
}
