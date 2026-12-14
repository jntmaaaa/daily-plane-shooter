using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShieldActive : MonoBehaviour
{
    [SerializeField] private sheled sheled;
    public void ActivateShield()
    {
        if(sheled.gameObject.activeSelf==false)
        {
            sheled.gameObject.SetActive(true);
        }
        else
        {
            sheled.repairShield();
        }
    }
}
