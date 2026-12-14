using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class basketball : Meteor
{
    private void Awake()
    {
        damage = Setting.instance.BasketballDamage;
        Score = Setting.instance.basketballScore;
        minSpeed = Setting.instance.BasketballMinSpeed;
        maxSpeed=Setting.instance.BasketballMaxSpeed;
        minHealth = Setting.instance.basketballMinHealth;
        maxHealth=Setting.instance.basketballMaxHealth;
    }
}
