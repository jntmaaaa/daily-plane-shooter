using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Íæ¼ÒÉä»÷
public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject laserBullet;
    [Header("Basic Attack")]
    [SerializeField] private Transform basicShootPoint;

    [Header("Upgrade Points")]
    [SerializeField] private Transform leftCanon;
    [SerializeField] private Transform rightCanon;
    [SerializeField] private Transform SecondleftCanon;
    [SerializeField] private Transform SecondRightCanon;

    [Header("Upgrade Rotation Points")]
    [SerializeField] private Transform leftRotationCanon;
    [SerializeField] private Transform rightRotationCanon;

    [SerializeField] private AudioSource audioSource;

    private int upgradeLevel = 0;

    [SerializeField] private int maxUpgradeLevel;











    [SerializeField] private float shootingInterval;
    private float intervalReset;
    // Start is called before the first frame update
    void Start()
    {
        maxUpgradeLevel = Setting.instance.maxLevel;
        shootingInterval = Setting.instance.PlayerShootInterver;


        intervalReset = shootingInterval;


    }

    // Update is called once per frame
    void Update()
    {
        shootingInterval -= Time.deltaTime;
        if (shootingInterval <= 0)
        {
            Shoot();
            shootingInterval = intervalReset;
        }
    }

    private void Shoot()
    {
        audioSource.Play();

        switch (upgradeLevel)
        {
            case 0:
                Instantiate(laserBullet, basicShootPoint.position, Quaternion.identity);
                break;
            case 1:
                Instantiate(laserBullet, leftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, rightCanon.position, Quaternion.identity);
                break;
            case 2:
                Instantiate(laserBullet, basicShootPoint.position, Quaternion.identity);
                Instantiate(laserBullet, leftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, rightCanon.position, Quaternion.identity);
                break;
            case 3:
                Instantiate(laserBullet, basicShootPoint.position, Quaternion.identity);
                Instantiate(laserBullet, leftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, rightCanon.position, Quaternion.identity);
                Instantiate(laserBullet, SecondleftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, SecondRightCanon.position, Quaternion.identity);

                break;
            case 4:
                Instantiate(laserBullet, basicShootPoint.position, Quaternion.identity);
                Instantiate(laserBullet, leftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, rightCanon.position, Quaternion.identity);
                Instantiate(laserBullet, SecondleftCanon.position, Quaternion.identity);
                Instantiate(laserBullet, SecondRightCanon.position, Quaternion.identity);

                Instantiate(laserBullet, leftRotationCanon.position, leftRotationCanon.rotation);
                Instantiate(laserBullet, rightRotationCanon.position, rightRotationCanon.rotation);
                break;
            default: break;
        }



        
    }

    public void IncreaseUpgrade(int increaseAmount)
    {
        upgradeLevel += increaseAmount;
        if(upgradeLevel>maxUpgradeLevel)
        {
            upgradeLevel= maxUpgradeLevel;
        }
    }
    public void DecreaseUpgrade()
    {
        upgradeLevel--;
        if(upgradeLevel<0)
        {
            upgradeLevel= 0;
        }
    }
}
