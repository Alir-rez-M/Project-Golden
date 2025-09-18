using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrapSpawner : MonoBehaviour
{
    [SerializeField] private GameObject crabSpawn;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(crabSpawn, transform.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
