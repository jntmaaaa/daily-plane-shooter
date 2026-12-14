using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BackGroundSound : MonoBehaviour
{
    public static BackGroundSound instance;
    public AudioSource backGroundSound;
    public AudioClip[] audioClips;
    public AudioClip BossClip;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private AudioClip StartClip;
    [SerializeField] private AudioClip SelectionClip;



    public void Selectionclip()
    {
        AudioSource.PlayClipAtPoint(SelectionClip, transform.position, 1f);
    }

    public void Startclip()
    {
        AudioSource.PlayClipAtPoint(StartClip, transform.position, 1f);
    }

    // Start is called before the first frame update
    void Start()
    {
        
        

        instance= this;
        int i=Random.Range(0,audioClips.Length);
        backGroundSound.clip = audioClips[i];
        Begin();
        if(text!=null)
        {
            text.text = "“Ù¿÷πÿ";
        }
        

    }

    public void BackGroundButton()
    {
        

        if(backGroundSound.isPlaying)
        {
            Stop();
            text.text = "“Ù¿÷ø™";

        }
        else
        {
            Begin();
            text.text = "“Ù¿÷πÿ";
        }
    }
    public void Begin()
    {
        backGroundSound.Play();
    }
    public void Stop()
    {
        backGroundSound.Stop();
    }
    public void Boss()
    {
        Stop();
        backGroundSound.clip = BossClip;
        Begin();
    }

}
