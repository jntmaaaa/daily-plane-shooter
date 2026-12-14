using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sheled : MonoBehaviour
{
    [SerializeField] private int maxShield ;
    private int hitsToDestroy;
    public bool protection =false;
    [SerializeField] private GameObject[] shieldBase;

    private void Awake()
    {
        maxShield = Setting.instance.maxShield;
    }


    private void OnEnable()
    {
        hitsToDestroy++;
        UpdateUI();

        protection= true;
    }

    private void DamageHield()
    {
        hitsToDestroy--;
        if(hitsToDestroy<=0)
        {
            hitsToDestroy = 0;
            protection= false;
            gameObject.SetActive(false);
        }
        UpdateUI();
    }
    private void UpdateUI()
    {
        for(int i=0; i<hitsToDestroy;i++)
        {
            shieldBase[i].SetActive(true);
        }
        for(int i=hitsToDestroy;i<shieldBase.Length;i++)
        {
            shieldBase[i].SetActive(false);
        }
    }
    public void repairShield()
    {
        hitsToDestroy++;
        if(hitsToDestroy>maxShield)
        {
            hitsToDestroy=maxShield;
        }
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out Enemy enemy))
        {
            if(collision.CompareTag("Boss"))
            {
                if(PlayerStates.instance.canBeDamaged && BossController.instance.testState!=BossState.death)
                {
                    hitsToDestroy = 0;
                    DamageHield();
                    PlayerStates.instance.Wu_Di();
                }
               
                return;
            }


            enemy.TakeDamage(100);
            if (PlayerStates.instance.canBeDamaged)
            {
                DamageHield();
                PlayerStates.instance.Wu_Di();
            }
            
        }
        else
        {
            Destroy(collision.gameObject);
            if(PlayerStates.instance.canBeDamaged)
            {
                DamageHield();
                PlayerStates.instance.Wu_Di();
            }
            
        }
    }

}
