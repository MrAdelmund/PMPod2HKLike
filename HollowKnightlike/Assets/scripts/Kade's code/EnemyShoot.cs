using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(GuardEnemyHealth))]
public class EnemyShoot : MonoBehaviour
{
    [Header("Attack")]
    public GameObject bullet;
   
    public float bulletSpeed = 0f;
    public int enemyhealth = 1;
    public float attackTime = 1f;
    public float windupTime = .1f;
    
    public float shotTime = 0;
    [Header("Player")]
    GameObject player;
    float timer = 0;
    float windTimer = 0;
    [Header("Range")]
    public float shootTriggerDistance = 5;
    public Transform firePoint;
    private Rigidbody2D rb2d;
    public Animator anim;
    bool hasShot = false;

    

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        GetComponent<GuardEnemyHealth>().isInvulnerable = true; //Guard Enemy Health.cs is required for this to do stuff, this makes it so the invulnerability works
        
    }

    void Update()
    {
        GetComponent<GuardEnemyHealth>().isInvulnerable = true;

        Vector3 playerDistance = player.transform.position - transform.position;

        if (playerDistance.magnitude < shootTriggerDistance)
        {
            //THE PLAYER IS CLOSE, GET 'EM

            anim.SetBool("Idle", false);

            windTimer += Time.deltaTime;// Starts the timer to start the windup animation

            if (windTimer < windupTime) //starts the windup animation
            {
                anim.SetBool("windingUp", true);
            }
            else 
            {
                anim.SetBool("windingUp", false); //starts the attacking animation after windingUp is set to false

                anim.SetBool("Attacking", true);

                GetComponent<GuardEnemyHealth>().isInvulnerable = false; //vulnerable while attacking, like the shield guys in Silksong


                timer += Time.deltaTime;
                if (timer >= shotTime && !hasShot )
                {

                        //spawns bullet/"hit and destroys it after

                        GameObject shot = Instantiate(bullet, firePoint.position, Quaternion.identity);
                        playerDistance.Normalize();
                        shot.GetComponent<Rigidbody2D>().linearVelocity = playerDistance * bulletSpeed;
                        Destroy(shot, .1f);
                        hasShot = true;
                }

                if (timer >= attackTime)
                {
                    //resets timers so attack can restart
                    anim.SetBool("Attacking", false);
                    timer = 0;
                    windTimer = 0;
                    hasShot = false;
                    GetComponent<GuardEnemyHealth>().isInvulnerable = true;
                }
            }
        }
        else
        {
            // Player is out of range: reset animations and timers

            anim.SetBool("windingUp", false);
            anim.SetBool("Attacking", false);
            anim.SetBool("Idle", true);
            GetComponent<GuardEnemyHealth>().isInvulnerable = true;
            windTimer = 0;
            timer = 0;
            hasShot = false;
        }

    }
    

}
