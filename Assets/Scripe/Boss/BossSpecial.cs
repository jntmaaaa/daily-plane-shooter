using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpecial : BossBaseState
{
    [SerializeField] private float speed;
    [SerializeField] private float waitTime;
    [SerializeField] private GameObject specialBullet;
    [SerializeField] private Transform shootingPoint;
    private Vector2 targetPoint;


    public override void Awake()
    {
        base.Awake();
        speed = Setting.instance.SpecialMoveSpeed;
        waitTime = Setting.instance.SpecialWaitTime;
    }

    protected override void Start()
    {
        base.Start();
        targetPoint = mainCam.ViewportToWorldPoint(new Vector3(0.5f, 0.7f));
    }
    IEnumerator RunSpecialState()
    {

        while(Vector2.Distance(transform.position, targetPoint) >0.01f      ) 
        {
            transform.position=Vector2.MoveTowards(transform.position, targetPoint, speed*Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(1f);
        Instantiate(specialBullet, shootingPoint.position, Quaternion.identity) ;
        yield return new WaitForSeconds(waitTime);
        bossController.ChangeState(BossState.fire);
    }
    public override void RunState()
    {
        StartCoroutine(RunSpecialState());
    }
    public override void StopState()
    {
        base.StopState();
    }

}
