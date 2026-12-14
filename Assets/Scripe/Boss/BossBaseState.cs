using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBaseState : MonoBehaviour
{
    protected Camera mainCam;


    protected float maxLeft;
    protected float maxRight;
    protected float maxDown;
    protected float maxUp;
    protected BossController bossController;


    public virtual void Awake()
    {
        mainCam=Camera.main;
        bossController=GetComponent<BossController>();
    }
    // Start is called before the first frame update
    protected virtual void Start()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
        if(mainCam==null)
        {
            mainCam = Camera.main;
        }


        maxLeft = mainCam.ViewportToWorldPoint(new Vector2(0.5f, 0)).x;
        maxRight = mainCam.ViewportToWorldPoint(new Vector2(0.85f, 0)).x;
        maxDown = mainCam.ViewportToWorldPoint(new Vector2(0, 0.6f)).y;
        maxUp = mainCam.ViewportToWorldPoint(new Vector2(0, 0.9f)).y;
    }
    public virtual void RunState()
    {

    }
    public virtual void StopState()
    {
        StopAllCoroutines();
    }
 
}
