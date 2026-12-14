using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager endManager;
    public bool GameOver=false;
    public PanerlController panerlController;
    private TextMeshProUGUI scoreTextComponent;
    private int score;

    [HideInInspector] public string lvlUnlock = "LevelUnlock";




    private void Awake()
    {
        
 


        if(endManager == null)
        {
            endManager = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }
    private void ScoreSet()
    {
        PlayerPrefs.SetInt("Score"+SceneManager.GetActiveScene().name, score);
        int highScore = PlayerPrefs.GetInt("HighScore" + SceneManager.GetActiveScene().name, 0);
        if(score> highScore)
        {
            PlayerPrefs.SetInt("HighScore" + SceneManager.GetActiveScene().name, score);

        }
        score = 0;
    }

    public void UpdateScore(int addScore)
    {
        score += addScore;
        scoreTextComponent.text = "Score:" + score.ToString();
    }
    public void WinGame()
    {
        ScoreSet();
        panerlController.ActiveWin();
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
        if(nextLevel>PlayerPrefs.GetInt(lvlUnlock,0))
        {
            PlayerPrefs.SetInt(lvlUnlock,nextLevel);
        }
    }

    public void LoseGame()
    {
        score = 0;
        panerlController.ActiveLose();
    }



    public void RegisterPanelController(PanerlController pc)
    {
        panerlController= pc;
    }

    public void ResolveGame()
    {
        if(GameOver==false)
        {
            WinGame();
        }
        else
        {
            LoseGame();
        }
    }


    public void StartResolveSequence()//游戏结束结算
    {
        StopCoroutine(nameof(ResolveSequence));
        StartCoroutine(ResolveSequence());
    }
    private IEnumerator ResolveSequence()
    {
 
        yield return new WaitForSeconds(1);

        if ((GameObject.FindGameObjectWithTag("Enemy")==null&& GameObject.FindGameObjectWithTag("Boss") == null )|| GameOver  )
        {

            //Debug.Log("无敌人");
            ResolveGame();//结算
            
        }
        else
        {
            //Debug.Log("有敌人");
            StartResolveSequence();//递归重新检测


        }
        
    }
    public void RegistScoreText(TextMeshProUGUI scoreText)
    {
        scoreTextComponent = scoreText;
    }

}
