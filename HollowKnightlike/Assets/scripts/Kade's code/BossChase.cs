using Pathfinding;
using UnityEngine;

public class BossChase : MonoBehaviour
{
    [Header("Chase Reference")]
    public SpriteRenderer enemySprite;
    public Transform player;
    private Rigidbody2D rb2d;
    private Rigidbody2D rb;
    public Animator anim;
    private bool facingRight = true;
    bool isMoving = false;
    IAstarAI ai;



    [Header("Chase Settings")]
    public float chaseDistance = 5.0f;



    void Start()
    {
        ai = GetComponent<IAstarAI>();
        GameObject player = GameObject.FindWithTag("Player");
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }


    void Update()
    {
        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        float distance = Vector2.Distance(transform.position, player.position);
        if (direction.x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        if (distance >= chaseDistance)
        {
            ai.destination = player.position;

        }
        if (rb2d != null && anim != null)
        {
            // Check if horizontal movement is happening
            bool isMovingVerticle = Mathf.Abs(rb2d.linearVelocity.y) > 0.01f;
            bool isMovingHorizontal = Mathf.Abs(rb2d.linearVelocity.x) > 0.01f; ;
            if (isMovingVerticle || isMovingHorizontal)
            {
                anim.SetBool("Walking", true);
            }
            else
            {
                anim.SetBool("Walking", false);
            }

            

        }

    }

    void LookAtPlayer()
    {
        if (player.position.x < transform.position.x && !facingRight)
        {
            enemySprite.flipX = false;
        }
        else if (player.position.x > transform.position.x && facingRight)
        {
            enemySprite.flipX = true;
        }
    }
}
