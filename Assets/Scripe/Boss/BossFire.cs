using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossFire : BossBaseState
{
    [SerializeField] private float speed;
    [SerializeField] private float shootRate;
    [SerializeField] private GameObject bulletPrefab;
    [Header("Shooting Points")]
    [SerializeField] private Transform[] shootPoint;

    public override void Awake()
    {
        base.Awake();
        speed = Setting.instance.FireMoveSpeed;
        shootRate = Setting.instance.FireInervel;
    }

    public override void RunState()
    {
 
        StartCoroutine(RunFireState());

    }
    


    public override void StopState()
    {
        base.StopState();
    }
    IEnumerator RunFireState()
    {
        float shootTImer = 0f;
        float fireStateTimer = 0f;
        float fireStateExitTime=Random.Range(5f, 10f);
        Vector2 targetPosition=new Vector2 (Random.Range(maxLeft,maxRight),Random.Range(maxDown,maxUp));
        while (fireStateTimer< fireStateExitTime)
        {
            if(Vector2.Distance(transform.position,targetPosition)>0.01f) 
            { 
                transform.position=Vector2.MoveTowards(transform.position,targetPosition,speed*Time.deltaTime);
            }
            else
            {
                targetPosition= new Vector2(Random.Range(maxLeft,maxRight),Random.Range(maxDown,maxUp));
            }
            shootTImer+= Time.deltaTime;    
            if(shootTImer>= shootRate)
            {
                for(int i =0;i<shootPoint.Length;i++)
                {
                    Instantiate(bulletPrefab, shootPoint[i].position, Quaternion.identity);
                }
                shootTImer= 0f;
            }
            yield return new WaitForEndOfFrame();
            fireStateTimer+= Time.deltaTime;
        }
        bossController.ChangeState(BossState.special);

        //int randomPick = Random.Range(0, 2);
        //if(randomPick==0)
        //{
        //    bossController.ChangeState(BossState.fire);
        //}
        //else
        //{
        //    bossController.ChangeState(BossState.special);
        //}

    }
}
