using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [Header("Attack Reference")]
    public GameObject bullet;
    public Transform firePoint;
    GameObject player;
    float timer = 0;
    float windTimer = 0;
    private Rigidbody2D rb2d;
    public Animator anim;


    [Header("Attack Settings")]
    public float bulletSpeed = 0f;
    public float attackTime = 1;
    public float shotTime = .3f;
    public float windupTime = .1f;
    public float shootTriggerDistance = 5;

    bool hasShot = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {

        Vector3 playerDistance = player.transform.position - transform.position;

        if (playerDistance.magnitude < shootTriggerDistance)
        {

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

                timer += Time.deltaTime;
                if (timer >= shotTime && !hasShot)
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
                }
            }
        }
        else
        {
            // Player is out of range: reset animations and timers

            anim.SetBool("windingUp", false);
            anim.SetBool("Attacking", false);
            anim.SetBool("Idle", true);
            windTimer = 0;
            timer = 0;
            hasShot = false;
        }

    }


}
