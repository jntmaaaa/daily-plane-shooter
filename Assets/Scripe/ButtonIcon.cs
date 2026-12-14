using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonIcon : MonoBehaviour
{
    [SerializeField] private Button[] lvlButton;
    [SerializeField] private Sprite unlockedIcon;
    [SerializeField] private Sprite lockedIcon;
    [SerializeField] private int firstLevelBuildIndex;
    private int unlockedLvL;
    private void Awake()
    {
        if(EndGameManager.endManager==null)
        {
            unlockedLvL = firstLevelBuildIndex;
        }
        else
        {
            unlockedLvL = PlayerPrefs.GetInt(EndGameManager.endManager.lvlUnlock, firstLevelBuildIndex);
        }
        
        for(int i=0;i<lvlButton.Length;i++)
        {
            if(i+firstLevelBuildIndex<=unlockedLvL)
            {
                lvlButton[i].interactable = true;
                lvlButton[i].image.sprite = unlockedIcon;
                TextMeshProUGUI text = lvlButton[i].GetComponentInChildren<TextMeshProUGUI>();
                text.text=(i+1).ToString();
                text.enabled = true;
            }
            else
            {
                lvlButton[i].interactable = false;
                lvlButton[i].image.sprite = lockedIcon;
                lvlButton[i].GetComponentInChildren<TextMeshProUGUI>().enabled = false;

            }
        }
    }
}
