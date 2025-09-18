using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControler : MonoBehaviour
{
    public static PlayerControler Instance;
    [SerializeField] private float speed;
    [SerializeField] private float jumpFactor;
    [SerializeField] private float shootingIntervalr;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private Animator playerAnimation;
    [SerializeField] private Transform startingPoint;
    [SerializeField] private GameObject gameOver;

    bool canLookRight = true;
    bool canJump = true;
    bool canShot = true;
    
    private bool CanLookRight { get { return canLookRight; }
    set
        {
            canLookRight = value;
            if (value)
            {
                transform.localScale = new Vector3(0,0,0) ;
                return;
            }
                transform.localScale = new Vector3(-1,0,0) ;
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandelJump();
        PlayerMovement();
        ShootBullet();
        
        
       

    }
   

    private void HandelJump()
    {
        bool inputForJump = Input.GetKeyDown("space");
        if (inputForJump && canJump == true)
        {
            playerAnimation.SetBool("Jumping", true);
            canJump = false;
            player.velocity = new Vector2(player.velocity.x, jumpFactor);
        }

    }

    private void ShootBullet()
    {
        bool pressToShoot = Input.GetKey("mouse 0");
        if (pressToShoot && canShot)
        {
            canShot = false;
            Instantiate(bullet, shootingPoint.position, shootingPoint.rotation);
            StartCoroutine(ShootInterval());
        }
    }

    private IEnumerator ShootInterval()
    {
        yield return new WaitForSeconds(shootingIntervalr);
        canShot = true;
    }

    private void PlayerMovement()
    {
        float inputXMovement = Input.GetAxisRaw("Horizontal");
        float shootingInY = Input.GetAxisRaw("Vertical");
        if(shootingInY > 0)
        {
            shootingPoint.localRotation = Quaternion.Euler(0, 0, 90);
            playerAnimation.SetInteger("ShootUp", 1);
            return;
        }
        if (shootingInY < 0)
        {
            shootingPoint.localRotation = Quaternion.Euler(0, 0, 0);
            playerAnimation.SetInteger("ShootUp", -1);
        }
        



            HandelingPlayerRotations(inputXMovement);

        transform.position = new Vector2 (transform.position.x + inputXMovement * speed * Time.deltaTime, transform.position.y ) ;

    }

    private void HandelingPlayerRotations(float inputXMovement)
    {
        if (inputXMovement < 0)
        {
            
            transform.localRotation = Quaternion.Euler(0, 180, 0);
            playerAnimation.SetInteger("ToRight", -1);
            shootingPoint.localRotation = Quaternion.Euler(0, 0, 0);
            
        }
         if (inputXMovement > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            playerAnimation.SetInteger("ToRight", 1);
            shootingPoint.localRotation = Quaternion.Euler(0,1800, 0);

            

        }
        if (inputXMovement == 0)
        {
            playerAnimation.SetInteger("ToRight", 0);;


        }

    }
    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground" || collision.gameObject.tag == "Platform")
            
        {
            playerAnimation.SetBool("Jumping", false);
            canJump = true;
        }
        if (collision.gameObject.tag == "EndOfLevel")
        {
            gameOver.SetActive(true);
        }
        
        
        
    }
    
    
    
    

}
