using UnityEngine;

public class GuardEnemyHealth : MonoBehaviour
{
    //Goal is to modify this into taking damage only during a specific timing, in this case while the attack animation plays
    [Header("Invulnerability from another code, probably will show nothing")]
    public bool isInvulnerable { get; set; } = true;
    //get the animation to change the previous code

    [Header("Animator")]
    public Animator TEenemyAnim;
    private Rigidbody2D rb2d;
    public Animator anim;


    public void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        health = 3;
    }
    [Header("Variables")]
    public int health;
    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.gameObject.tag == "Spinner")
        {
            Debug.Log("Enemy was shot!");
            health -= 2;
            if (health <= 0)
            {
                Debug.Log("Enemy Down!");
                Destroy(gameObject);
            }

        }

    }
    public void PrintEvent(string s)
    {
        Debug.Log("PrintEvent called at " + Time.time + " with a value of " + s);
    }

    public void AttackStart()
    {
        isInvulnerable = false;
        anim.SetBool("Invulnerable", false);
    }
    public void AttackEnd()
    {
        isInvulnerable = true;
        anim.SetBool("Invulnerable", true);
    }

    public void TakeDamage(int damage)
    {
        //if invulnerable, will play this code
        if (isInvulnerable)
        {
            //this did nothing
        }
        else
        {
            health -= damage;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}


