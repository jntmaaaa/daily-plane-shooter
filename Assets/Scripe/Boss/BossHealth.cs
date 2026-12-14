using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public static BossHealth Instance;
    public Transform target; // 目标物体
    public Slider Healthslider;    // 滑动条的RectTransform
    private RectTransform sliderTransform;
    [SerializeField] private TextMeshProUGUI healthText;
    private void Awake()
    {
        Instance = this;
        sliderTransform=Healthslider.GetComponent<RectTransform>();
        if (target != null && sliderTransform != null)
        {
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(target.position);
            sliderTransform.position = screenPosition; // 更新滑动条的位置
        }
    }

    private void Update()
    {
        if (target != null && sliderTransform != null)
        {
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(target.position);
            sliderTransform.position = screenPosition; // 更新滑动条的位置
        }
    }

    public void ChangeHealth(float currenHealth,float maxHealth)
    {
        Healthslider.value = (currenHealth / maxHealth);
        healthText.text= currenHealth.ToString()+"/"+maxHealth.ToString();
    }



}


