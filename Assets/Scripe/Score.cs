using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        TextMeshProUGUI textMeshProUGUI = GetComponent<TextMeshProUGUI>();
        EndGameManager.endManager.RegistScoreText(textMeshProUGUI);
        textMeshProUGUI.text = "Score:0";
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
