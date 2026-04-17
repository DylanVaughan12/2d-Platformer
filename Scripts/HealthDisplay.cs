using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(iHealable))]
public class HealthDisplay : MonoBehaviour
{
    [SerializeField] private GameObject healthOwner;
    [SerializeField] private TextMeshProUGUI healthText;

    private iHealable iHeal;
    private iIncreaseAmmo iAmmo;
    private iLives iLives;

    void Awake()
    {
        iHeal = healthOwner.GetComponent<iHealable>();
        iAmmo = healthOwner.GetComponent<iIncreaseAmmo>();
        iLives = healthOwner.GetComponent<iLives>();
        if (iHeal == null)
            Debug.LogError("healthOwner does not implement iHealable");
    }

    void Update()
    {
        healthText.text = "Health: " + iHeal.ShowHealth() + "/" + iHeal.ShowMaxHealth() + "\n" + "Ammo: " + iAmmo.GetAmmoAmount() + "/" + iAmmo.GetMaxAmmoAmount() + "\n" + "Lives: " + iLives.GetLives();
    }
}
