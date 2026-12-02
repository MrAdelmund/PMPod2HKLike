using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    public float maxHP = 10f;
    public float currentHP = 10f;
    public BossHealthBar HPbar;

    void Start()
    {
        currentHP = maxHP;
        HPbar.Setmaxhealth(maxHP);
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        HPbar.Sethealth(currentHP);

        if (currentHP <= 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene(8);

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)

    {
        if (collision.gameObject.tag == "Spinner")
        {
            Debug.Log("Enemy was shot!");
            currentHP -= 2;
            if (currentHP <= 0)
            {
                Debug.Log("Enemy Down!");
                Destroy(gameObject);
                SceneManager.LoadScene(8);
            }

        }

    }
}
