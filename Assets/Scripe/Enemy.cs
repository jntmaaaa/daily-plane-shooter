using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//µÐÈËµÄ¸¸Àà
public class Enemy : MonoBehaviour
{
    public float health;
    public Rigidbody2D rb;
    public float damage;
    public GameObject explosion;
    [SerializeField] public int Score;
    [SerializeField] private ScritableObjectExample powerUpSpawner;
    private bool canBuff = true;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        HurtSequence();
        if (health <= 0)
        {

            DeathSequence();

        }
    }
    public virtual void HurtSequence()
    {

    }
    public virtual void DeathSequence()
    {
        EndGameManager.endManager.UpdateScore(Score);
        if (powerUpSpawner != null&&canBuff)
        {
            canBuff= false;
            powerUpSpawner.SpawnPowerUp(transform.position);
            
        }
    }
}
