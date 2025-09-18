using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulltetBehaviour : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed;
    void Start()
    {
        
    }
    void Update()
    {
        rb.velocity = transform.right * speed;
        Destroy(gameObject, 2.5f);
    }
}
