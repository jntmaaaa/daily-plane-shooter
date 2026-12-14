using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//Íæ¼Ò×´Ì¬
public class PlayerStates : MonoBehaviour
{
    public static PlayerStates instance;
    [SerializeField] private float maxHealth;
    private float health;
    [SerializeField] private Slider healthFill;
    [SerializeField] private GameObject explosion;
    [SerializeField] private Animator animator;
    [SerializeField] private sheled sheled;
    
    private PlayerShoot playerShoot;


    [SerializeField] public float wudiTime;
    public bool canBeDamaged = true;

    [SerializeField] private AudioClip damageClip;

    [SerializeField] private AudioClip[] commonDeath;
    [SerializeField] private AudioClip[] bossDeath;


    private void Awake()
    {
        maxHealth = Setting.instance.PlayerHealth;
        wudiTime = Setting.instance.wudiTime;
    }

    // Start is called before the first frame update
    void Start()
    {
        instance= this;
        health = maxHealth;
        healthFill.value = health / maxHealth;
        EndGameManager.endManager.GameOver = false;
        playerShoot= GetComponent<PlayerShoot>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AddHealth(int healAmount)
    {
        health += healAmount;
        if(health>maxHealth)
        {
            health = maxHealth;
        }

        healthFill.value = health / maxHealth;
    }
    public void PlayerTakeDamage(float damage)
    {
        if (sheled.protection)
            return;


        if(canBeDamaged)
        {
            health -= damage;
            if(health>0)
            {
                AudioSource.PlayClipAtPoint(damageClip, transform.position, 1f);
            }
            
            playerShoot.DecreaseUpgrade();
            
            healthFill.value = health / maxHealth;


            animator.SetTrigger("Damage");
            StartCoroutine(WuDi());
        }
        
        if (health <= 0)
        {
           
            Death();
        }
    }
    public void Death()
    {
        BackGroundSound.instance.Stop();
        if (GameObject.FindGameObjectWithTag("Boss")==null)
        {
            int i =Random.Range(0,commonDeath.Length);
            AudioSource.PlayClipAtPoint(commonDeath[i], transform.position, 1f);
        }
        else
        {
            int i =Random.Range(0,bossDeath.Length);
            AudioSource.PlayClipAtPoint(bossDeath[i], transform.position, 1f);
        }
        EndGameManager.endManager.GameOver = true;
        EndGameManager.endManager.StartResolveSequence();
        

        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(gameObject);
    }
    public IEnumerator WuDi()
    {
        canBeDamaged = false;
        yield return new WaitForSeconds(wudiTime);
        canBeDamaged= true;
    }

    public void Wu_Di()
    {
        StartCoroutine(WuDi());
    }
}
