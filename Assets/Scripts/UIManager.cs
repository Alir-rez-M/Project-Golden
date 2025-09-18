using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private TextMeshProUGUI gameoverScore;
    [SerializeField] private GameObject player;

    void Start()
    {
        gameoverScore.text = " Your Score : " + player.GetComponent<ScoreMnager>().returnScore().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
