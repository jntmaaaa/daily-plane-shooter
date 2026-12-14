using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



public enum BossState
{
    enter, fire, special, death
}
public class BossController : MonoBehaviour

{
    
    public static BossController instance;
    [SerializeField] private BossEnter bossEnter;
    [SerializeField] private BossFire bossFire;
    [SerializeField]private BossSpecial bossSpecial;
    [SerializeField ] private BossDeath bossDeath;
    [SerializeField] protected float SpecialHeal;


    [SerializeField] private AudioClip[] deathClip;
    [SerializeField] private AudioClip[] specialClip;
    [SerializeField] private AudioClip[] EnterClip;
     public  AudioSource audioSource;


    public BossState testState;
    
    [SerializeField] private Animator animator;

    private void Awake()
    {
        instance= this;
        SpecialHeal = Setting.instance.SpecialHeal;

    }


    public void ChangeState(BossState state)
    {
        int i;
        switch (state)
        {
            case BossState.enter:
                i = Random.Range(0, EnterClip.Length);
                audioSource.clip= EnterClip[i];
                audioSource.Play();



                testState = BossState.enter;

                bossEnter.RunState();
                break;
            case BossState.fire:
                testState = BossState.fire;
                animator.SetBool("Big", false);
                bossFire.RunState();
                break;
            case BossState.special:
                i =Random.Range(0, specialClip.Length);
                audioSource.clip= specialClip[i];
                audioSource.Play();

                BossStats.Instance.Heal(SpecialHeal);


                testState = BossState.special;
                animator.SetBool("Big", true);

                bossSpecial.RunState();
                break;
            case BossState.death:
                i = Random.Range(0, deathClip.Length);
                audioSource.clip= deathClip[i];
                audioSource.Play();
                BackGroundSound.instance.Stop();



                testState= BossState.death;
                animator.SetTrigger("Die");
                bossEnter.StopState();
                bossFire.StopState();
                bossSpecial.StopState();
                bossDeath.RunState();
                break;

        }
    }


    // Start is called before the first frame update
    void Start()
    {
        ChangeState(BossState.enter);
        BackGroundSound.instance.Boss();
 
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
