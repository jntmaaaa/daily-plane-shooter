using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStats : Enemy
{
    public static BossStats Instance { get; private set;}
    [SerializeField] private BossController bossController;
    private SpriteRenderer spriteRenderer;
    private float maxHealth;


    private void Awake()
    {
        health = Setting.instance.BossHealth;
        damage = Setting.instance.BossCommonDamage;
        Score=Setting.instance.BossScore;


        Instance = this;
        maxHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
       
        
    }
    private void Start()
    {
        BossHealth.Instance.ChangeHealth(health, maxHealth);
    }
    public override void HurtSequence()
    {
        BossHealth.Instance.ChangeHealth(health, maxHealth);
        if (spriteRenderer.enabled && bossController.testState !=BossState.death)
        {
            StartCoroutine(Damage());
        }
    }

    IEnumerator Damage()
    {
       spriteRenderer.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.enabled = true;
       
    }
    public override void DeathSequence()
    {
        base.DeathSequence();
        bossController.ChangeState(BossState.death);
        Instantiate(explosion, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            if(bossController.testState != BossState.death)
            {
                collision.GetComponent<PlayerStates>().PlayerTakeDamage(damage);
            }
            
        }
    }
    public void Heal(float heal)
    {
        health += heal;
        if(health>maxHealth)
        {
            health = maxHealth;
        }
        BossHealth.Instance.ChangeHealth(health, maxHealth);
    }
}
