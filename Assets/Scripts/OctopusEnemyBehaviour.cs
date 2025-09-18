using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class OctopusEnemyBehaviour : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private float shootingInterval;
    [SerializeField] private GameObject player;
    [SerializeField] private Animator octopus;
    [SerializeField] private float distanceToShoot;
    bool canShoot = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            float distance = Vector2.Distance(player.transform.position, transform.position);
            Vector2 playerPosition = player.transform.position - transform.position;
            float angle = Mathf.Atan2(playerPosition.y, playerPosition.x) * Mathf.Rad2Deg;
            shootingPoint.localRotation = Quaternion.Euler(0f, 0f, angle);
            if (distance < distanceToShoot)
            {
                ShootLeft();
                ShootRight(angle);
            }

        }


    }

    private void ShootRight(float angel)
    {
        RaycastHit2D[] shootRight = Physics2D.RaycastAll(transform.position, Vector2.right, 8f);
        foreach (var item in shootRight)
        {
            if (item.transform != null && item.transform.gameObject.tag == "Player")
            {

                transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                shootingPoint.localRotation = Quaternion.Euler(0f, 180f, angel);
            }
        }


        if ( canShoot)
            {
                canShoot = false;
                transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                shootingPoint.localRotation = Quaternion.Euler(0f, 180f, angel);
                Instantiate(enemyBullet, shootingPoint.position, shootingPoint.rotation);
                StartCoroutine(EnemyShootingInterval());
            }
        
    }

    private void ShootLeft()
    {
        RaycastHit2D[] shootLeft = Physics2D.RaycastAll(transform.position, Vector2.left, 8f);
        foreach (var item in shootLeft)
        {
            if (item.transform != null && item.transform.gameObject.tag == "Player")
            {

                transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            }
        }

        if (  canShoot)
            {
                canShoot = false;
                transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                Instantiate(enemyBullet, shootingPoint.position, shootingPoint.rotation);
                StartCoroutine(EnemyShootingInterval());
            }
        
    }


    private IEnumerator EnemyShootingInterval()
    {
        yield return new WaitForSeconds(shootingInterval);
        canShoot = true;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "PlayerBullet")
        {
            octopus.SetTrigger("Destroy");
        }
        
    }
}
