using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CrabEnemyBehaviour : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float speed;
    [SerializeField] private float explosionInterval;
    [SerializeField] private Animator crabAnimator;
    [SerializeField] private float attackRanage;
    BoxCollider2D crabColider;
    Transform playerPlace;
    // Start is called before the first frame update
    void Start()
    {
        crabColider = GetComponent<BoxCollider2D>();
        playerPlace = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        ChasingToLeft();
        ChaseToRight();

    }

    private void ChaseToRight()
    {
        RaycastHit2D[] ChaceRight = Physics2D.RaycastAll(transform.position, Vector2.right, attackRanage);
        foreach (var item in ChaceRight)
        {
            if (item.transform != null && item.transform.gameObject.tag == "Player")
            {
                crabAnimator.SetInteger("ChaseToLeftAndRIght", 1);
                transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                transform.position = Vector2.MoveTowards(transform.position, new Vector2(playerPlace.position.x, transform.position.y), speed * Time.deltaTime);
            }

        }
    }

    private void ChasingToLeft()
    {
        RaycastHit2D[] ChaceLeft = Physics2D.RaycastAll(transform.position, Vector2.left, attackRanage);
        foreach (var item in ChaceLeft)
        {
            if (item.transform != null && item.transform.gameObject.tag == "Player")
            {
                crabAnimator.SetInteger("ChaseToLeftAndRIght", 1);
                transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                transform.position = Vector2.MoveTowards(transform.position, new Vector2(playerPlace.position.x, transform.position.y), speed * Time.deltaTime);
            }
            
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" || collision.gameObject.tag == "PlayerBullet" )
        {
            crabAnimator.SetTrigger("Destroyed");
            Destroy(gameObject, explosionInterval);
            crabColider.enabled = false;
        }
    }
}
