using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface iIncreaseAmmo
{
    public void GiveAmmo(float ammoAmount);
    public void RemoveAmmo(float ammoAmount);
    public float GetAmmoAmount();
    public float GetMaxAmmoAmount();
}