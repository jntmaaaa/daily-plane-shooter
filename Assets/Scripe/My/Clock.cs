using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    [SerializeField] private Image clock;
    private float fillamount;
  
    // Update is called once per frame
    void Update()
    {
        if(WinCondition.Instance!=null)
        {
            fillamount = WinCondition.Instance.TimerClock();
        }

        clock.fillAmount = fillamount;
    }
}
