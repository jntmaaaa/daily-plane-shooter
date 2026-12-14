using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hair : Meteor
{
    private void Awake()
    {
        damage = Setting.instance.HairDamage;
        Score = Setting.instance.HairScore;
        minSpeed = Setting.instance.HairMinSpeed;
        maxSpeed = Setting.instance.HairMaxSpeed;
        minHealth = Setting.instance.HairMinHealth;
        maxHealth = Setting.instance.HairMaxHealth;
    }
}
