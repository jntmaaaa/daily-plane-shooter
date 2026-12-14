using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Á÷ÐÇ
public class Meteor : Enemy
{
    [SerializeField] protected float minSpeed;
    [SerializeField] protected float maxSpeed;
    [SerializeField] protected float rotateSpeed;
    //[SerializeField] private ScritableObjectExample powerUpSpawner;
    protected float speed;
    [SerializeField] protected float maxHealth;
    [SerializeField] protected float minHealth;
    protected void Start()
    {
        health = Random.Range(minHealth, maxHealth);
        speed =Random.Range(minSpeed, maxSpeed);
        rb.velocity=Vector2.down*speed;
    }
    protected void Update()
    {
        transform.Rotate(0,0,rotateSpeed*Time.deltaTime);
    }

    public override void HurtSequence()
    {
      
    }
    public override void DeathSequence()
    {
        base.DeathSequence();
        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(gameObject);

    }
    protected void OnTriggerEnter2D(Collider2D otherColl)
    {
        if(otherColl.CompareTag("Player"))
        {
            Instantiate(explosion, transform.position, transform.rotation);
            PlayerStates player =otherColl.GetComponent<PlayerStates>();
            player.PlayerTakeDamage(damage);
            Destroy(gameObject);
        }   
        
       
    }
    protected void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
