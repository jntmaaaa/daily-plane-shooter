using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Íæ¼ÒµÄ×Óµ¯
public class LaserBullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;
    [SerializeField] private Rigidbody2D rb;

    private void Awake()
    {
        damage = Setting.instance.PlayerBulletDamage;
        speed= Setting.instance.PlayerBulletSpeed;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb.velocity=transform.up*speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Boss"))
        {
            if(BossController.instance.testState==BossState.death)
            {
                return;
            }
        }
        Enemy enemy =collision.GetComponent<Enemy>();
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
