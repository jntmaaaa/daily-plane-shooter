using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeCanvas : MonoBehaviour
{
    public static FadeCanvas fader;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Slider loadingBar;
    [SerializeField] private float changeValue;
    [SerializeField] private float waitTime;
    [SerializeField] private bool fadeStarted= false;


    private void Awake()
    {
        if(fader==null)
        {
            fader = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FadeIn());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator FadeIn()
    {

        loadingScreen.SetActive(false);
        fadeStarted = false;
        while(canvasGroup.alpha>0)
        {
            if(fadeStarted)
            {
                yield break;
            }
            canvasGroup.alpha -= changeValue;
            yield return new WaitForSeconds(waitTime);

        }
    }

    IEnumerator FadeOutString(string levelName)
    {
        if(canvasGroup.alpha>0)
        {
            yield break;
        }
        if(fadeStarted)
        {
            yield break;
        }
        fadeStarted= true;
        while(canvasGroup.alpha<1)
        {
            canvasGroup.alpha += changeValue;
            yield return new WaitForSeconds(waitTime);
        }

        AsyncOperation ao =SceneManager.LoadSceneAsync(levelName);
        ao.allowSceneActivation = false;
        loadingScreen.SetActive(true);
        loadingBar.value = 0;
        while(ao.isDone==false)
        {
            loadingBar.value = ao.progress / 0.9f;
            if(ao.progress==0.9f)
            {
                ao.allowSceneActivation=true;
            }


            yield return null;
        }
        SceneManager.LoadScene(levelName);
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(FadeIn());

    }
    public void FaderLoadString(string levelName)
    {
        StartCoroutine(FadeOutString(levelName));
    }
    IEnumerator FadeOutInt(int levelIndex)
    {
        if (fadeStarted)
        {
            yield break;
        }
        fadeStarted = true;
        while (canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += changeValue;
            yield return new WaitForSeconds(waitTime);
        }

        AsyncOperation ao = SceneManager.LoadSceneAsync(levelIndex);
        ao.allowSceneActivation = false;
        loadingScreen.SetActive(true);
        loadingBar.value = 0;
        while (ao.isDone == false)
        {
            loadingBar.value = ao.progress / 0.9f;
            if (ao.progress == 0.9f)
            {
                ao.allowSceneActivation = true;
            }


            yield return null;
        }
        SceneManager.LoadScene(levelIndex);
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(FadeIn());

    }
    public void FaderLoadInt(int levelInd)
    {
        StartCoroutine(FadeOutInt(levelInd));
    }
}
