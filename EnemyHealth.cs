using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 10;

    void Update()
    {
        //The enemy dies if his health reaches 0.
        if (health == 0)
        {
            Die();
        }
    }

    //defining the die function
    void Die()
    {
        Destroy(gameObject);
    }
}
