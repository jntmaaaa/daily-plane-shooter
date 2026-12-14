using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDeath : BossBaseState
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float Speed;
    [SerializeField] private float WaitTime = 2f;
    private bool finalAttack=false;
    [SerializeField] private AudioClip attackSound;

    public override void Awake()
    {
        base.Awake();
        Speed = Setting.instance.deathAttackSpeed;
    }
    public override void RunState()
    {
        EndGameManager.endManager.StartResolveSequence();
        //gameObject.SetActive(false);
        StartCoroutine(Attack());
    }
    IEnumerator Attack()
    {
        yield return new WaitForSeconds(WaitTime);
        rb.velocity = Vector2.down * Speed;
        finalAttack= true;
        AudioSource.PlayClipAtPoint(attackSound, transform.position, 1f);
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           if(finalAttack)
            {
                PlayerStates.instance.Death();
            }
        }
    }
}
