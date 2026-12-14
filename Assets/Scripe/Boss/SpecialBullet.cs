using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialBullet : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float speed;
    [SerializeField] private float rotatespeed;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject[] miniBullet;
    [SerializeField] private Transform[] spawnPoint;


    [SerializeField] private float minTime;
    [SerializeField] private float maxTime;

    private void Awake()
    {
        damage = Setting.instance.BossSpecialBulletDamage;
        speed= Setting.instance.BossSpecialBulletSpeed;
        minTime= Setting.instance.BossSpecialBulletMinTime;
        maxTime=Setting.instance.BossSpecialBulletMaxTime;
    }
    // Start is called before the first frame update
    void Start()
    {
        rb.velocity = Vector2.down * speed;
        StartCoroutine(Explode());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,0,rotatespeed*Time.deltaTime);
    }
    IEnumerator Explode()
    {
        float randomExplodeTime = Random.Range(minTime, maxTime);
        yield return new WaitForSeconds(randomExplodeTime);
        for(int i=0;i<spawnPoint.Length;i++)
        {
            Instantiate(miniBullet[i], spawnPoint[i].position, spawnPoint[i].rotation);
        }
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerStates>().PlayerTakeDamage(damage);
            Destroy(gameObject);
        }
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
