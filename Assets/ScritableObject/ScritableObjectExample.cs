using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[CreateAssetMenu(menuName = "ScriptableObject/PowerUpSpawner",fileName ="Spawner")]
public class ScritableObjectExample : ScriptableObject
{
    public int spwnThreshold ;
    public GameObject[] powerUp;
    public int canBuffSum;
    





    public void Begin()
    {
        spwnThreshold = Setting.instance.BuffGauss;
        canBuffSum = Setting.instance.canBuffSum;

    }

    public void SpawnPowerUp(Vector3 spawnPos)
    {
       
        if(canBuffSum== 0)
        {
            return;
        }

        int randomChance = Random.Range(0, 100);
        if(randomChance<spwnThreshold)
        {
            int randomPowerUp=Random.Range(0,canBuffSum);
         
            Instantiate(powerUp[randomPowerUp], spawnPos, Quaternion.identity);
             
            
            
            return;
        }
    }
    
}
