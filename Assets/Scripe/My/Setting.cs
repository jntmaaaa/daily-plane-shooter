using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Setting : MonoBehaviour
{
    public static Setting instance;
    public ScritableObjectExample example;
    private void Awake()
    {
        instance = this;

    }
    private void Start()
    {
        example.Begin();
    }

    // 玩家
    public float PlayerShootInterver;
    public float PlayerHealth;
    public float wudiTime;
    public int maxShield;
    public int maxLevel;



    //UI
    public float playTime;
    public int BossGauss;
    public float enemyInerver;
    public float MeteorInterver;


    //Boss
    public float deathAttackSpeed;
    public float FireMoveSpeed;
    public float FireInervel;
    public float SpecialHeal;
    public float SpecialMoveSpeed;
    public float SpecialWaitTime;
    public float BossHealth;
    public float BossCommonDamage;
    public int BossScore;
    public float MiniDamage;
    public float MiniSpeed;


    //篮球
    public float BasketballDamage;
    public float BasketballMaxSpeed;
    public float BasketballMinSpeed;
    public int basketballScore;
    public float basketballMaxHealth;
    public float basketballMinHealth;

    //hair
    public float HairDamage;
    public float HairMaxSpeed;
    public float HairMinSpeed;
    public int HairScore;
    public float HairMaxHealth;
    public float HairMinHealth;


    //绿色敌人
    public float greenHealth;
    public float greenDamage;
    public int greenScore;
    public float greenSpeed;
    public float greenIntervel;

    //绿色子弹
    public float greenBulletDamage;
    public float greenBulletSpeed;


    //紫色敌人
    public float purpleHealth;
    public float purpleDamage;
    public int purpleScore;
    public float purpleSpeed;
    public float purpleIntervel;


    //紫色子弹
    public float purpleBulletDamage;
    public float purpleBulletSpeed;



    //血包
    public int playerHealAmount;

    //Boss子弹
    public float BossBulletDamage;
    public float BossBulletSpeed;

    //玩家子弹
    public float PlayerBulletDamage;
    public float PlayerBulletSpeed;

    //Boss特殊子弹
    public float BossSpecialBulletDamage;
    public float BossSpecialBulletSpeed;
    public float BossSpecialBulletMinTime;
    public float BossSpecialBulletMaxTime;

    //掉落物体概率
    public int BuffGauss;
    public int canBuffSum;


}
