using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    public float enemyDamage = 5;
    public float attackCooldown = 1;

    public bool enemyCanAttack = true;

    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    //if the player touches the enemy then the player will take damage.
    void OnTriggerEnter(Collider Player)
    {
        if (Player.tag == "Player" && enemyCanAttack == true)
        {
            print("HOH");
            player.GetComponent<CombatSystem>().health -= enemyDamage;
            StartCoroutine(AttackCooldown(attackCooldown));
        }
        
    }
    private IEnumerator AttackCooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        enemyCanAttack = true;
    }
}
