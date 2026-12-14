using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenEnemy : Enemy
{
    [SerializeField] private float speed;
    private float shootTimer = 0;
    [SerializeField] private float shootInterval;
    [SerializeField] private Transform Left;
    [SerializeField] private Transform Right;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Animator animator;

    private void Awake()
    {
        health = Setting.instance.greenHealth;
        damage= Setting.instance.greenDamage;
        Score=Setting.instance.greenScore;
        speed= Setting.instance.greenSpeed;
        shootInterval = Setting.instance.greenIntervel;
    }
    // Start is called before the first frame update
    void Start()
    {
        rb.velocity = Vector2.down * speed;
        Instantiate(bullet, Left.position, Quaternion.identity);
        Instantiate(bullet, Right.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        shootTimer += Time.deltaTime;
        if (shootTimer >= shootInterval)
        {
            Instantiate(bullet, Left.position, Quaternion.identity);
            Instantiate(bullet, Right.position, Quaternion.identity);
            shootTimer = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D otherColl)
    {
        if (otherColl.CompareTag("Player"))
        {
            Instantiate(explosion, transform.position, transform.rotation);
            PlayerStates player = otherColl.GetComponent<PlayerStates>();
            player.PlayerTakeDamage(damage);
            Destroy(gameObject);
        }


    }
    public override void HurtSequence()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Dmg"))//通过标签方法判断是否是这个受击状态
            return;
        animator.SetTrigger("Damage");
    }
    public override void DeathSequence()
    {
        base.DeathSequence();
        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
