using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreMnager : MonoBehaviour
{
    // Start is called before the first frame update
    private  int score;
    [SerializeField] private TextMeshProUGUI ScoreIndicator;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ScoreIndicator.text = " Your Score : " + score.ToString();
        Debug.Log(score);
    }
    public void ScoreCalculator(int givenScore)
    {
        score += givenScore;
        if (score <= 0)
        {
            score = 0;
        }

    }
    public int returnScore()
    {
        return score;
    }
}
