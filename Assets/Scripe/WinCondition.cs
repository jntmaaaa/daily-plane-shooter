using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinCondition : MonoBehaviour
{
    public static WinCondition Instance { get; private set; }
    private float Timer;
    [SerializeField] private float possibleWinTime;
 

    [SerializeField] private GameObject[] spawner;
    [SerializeField] private bool hasBoss;
    [SerializeField] private int BossGauss;
    public bool canSpawnBoss =false;

    private void Awake()
    {
        possibleWinTime = Setting.instance.playTime;
        BossGauss = Setting.instance.BossGauss;
    }
    // Start is called before the first frame update
    void Start()
    {
        Instance= this;
        int Donothas=Random.Range(0,100);
        if (Donothas>BossGauss)
        {
            hasBoss = false;
        }
        else
        {
            hasBoss = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime;
        if(Timer > possibleWinTime||EndGameManager.endManager.GameOver==true)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        if (hasBoss == false || EndGameManager.endManager.GameOver == true)
        {
            EndGameManager.endManager.StartResolveSequence();
            
        }
        else
        {
            if(EndGameManager.endManager.GameOver == false)
            {
                canSpawnBoss = true; //确保是最后生成Boss  
            }
            
        }
        for (int i = 0; i < spawner.Length; i++)//停止生成实例化敌人
        {
            spawner[i].SetActive(false);
        }

        gameObject.SetActive(false);


    }
    public float TimerClock()
    {
        float clock = 1 - (Timer / possibleWinTime);
        clock=Mathf.Clamp(clock, 0, 1);
        return clock;
    }
}
