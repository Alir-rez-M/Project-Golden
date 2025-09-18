using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OctapusScore : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject player;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerBullet")
        {
            var score = player.GetComponent<ScoreMnager>();
            if (score != null)
            {
                score.ScoreCalculator(20);
            }
        }
    }
}
