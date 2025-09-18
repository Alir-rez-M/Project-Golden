using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrabDamage : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private int damage;
    [SerializeField] GameObject player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            var playerHealth = collision.GetComponent<PlayerHealth>();
            var score = collision.GetComponent<ScoreMnager>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            if (score != null)
            {
                score.ScoreCalculator(-30);
            }
        }
        if(collision.tag == "PlayerBullet")
        {

            var score = player.GetComponent<ScoreMnager>();
            if (score != null)
            {
                score.ScoreCalculator(+30);
                Debug.Log(score);
            }
        }
    }
}
