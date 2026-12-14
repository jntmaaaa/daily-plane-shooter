using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//紫色敌人的子弹
public class PurpleBullet : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody2D rb;

    private void Awake()
    {
        damage = Setting.instance.purpleBulletDamage;
        speed = Setting.instance.purpleBulletSpeed;
    }

    // Start is called before the first frame update
    void Start()
    {
      
        rb.velocity=Vector2.down*speed;
    }

    private void OnTriggerEnter2D(Collider2D otherColl)
    {
        if (otherColl.CompareTag("Player"))
        {
            
            PlayerStates player = otherColl.GetComponent<PlayerStates>();
            player.PlayerTakeDamage(damage);
            Destroy(gameObject);
        }


    }
    private void Update()
    {
        if(transform.position.y<PlayerController.Instance.GetMaxDown())
        {
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
