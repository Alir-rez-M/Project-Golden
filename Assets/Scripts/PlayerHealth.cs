using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private int health;
    [SerializeField] private TextMeshProUGUI healthIndicator;
    [SerializeField] private GameObject gameOver;

    private void Awake()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthIndicator.text = " HEALTH : " + health.ToString();
        Debug.Log(health);
    }
    public void TakeDamage(int damage)
    {
        
        health -= damage;
        
        if (health <= 0)
        {
            health = 0;
            healthIndicator.text = " X " + health.ToString();
            gameOver.SetActive(true);
            
            Destroy(gameObject);
        }
    }
}
