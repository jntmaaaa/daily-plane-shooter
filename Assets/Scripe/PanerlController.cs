using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 游戏胜利界面
public class PanerlController : MonoBehaviour
{
    [SerializeField] private CanvasGroup cGroup;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private GameObject loseScreen;
    // Start is called before the first frame update
    void Start()
    {
        EndGameManager.endManager.RegisterPanelController(this);
    }
    public void ActiveWin()
    {
        cGroup.alpha = 1.0f;
        winScreen.SetActive(true);
    }
    public void ActiveLose()
    {
        cGroup.alpha = 1.0f;
        loseScreen.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
