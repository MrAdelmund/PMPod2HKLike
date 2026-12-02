using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public Slider HP;

    public void Setmaxhealth(float Health)
    {
        HP.maxValue = Health;
        HP.value = Health;
    }

    public void Sethealth(float health)
    {
        HP.value = health;
    }
}
