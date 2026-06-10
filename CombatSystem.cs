using UnityEngine;
using System.Collections;

public class CombatSystem : MonoBehaviour
{
    Animator animator;

    public GameObject enemy;

    public LayerMask layersToCheck;

    public float attackDamage = 5;
    public float attackCooldown = 1;
    public float lastAttackCooldown = 1.5f;
    public float healthRegenCooldown = 2;
    public int attackComboNumber = 1;
    public float health = 50;
    public float fullHealth = 50;

    public bool canAttack = true;
    public bool canRegen = true;

    private Ray ray;
    private RaycastHit hit;
    public float attackLength;
    public float attackRadius;

    private bool drawAttackGizmo;
    private Vector3 attackPosition;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //if player health reach 0 then Player ded.
        if (health <= 0)
        {
            print("YOU DIED !");
            health = fullHealth;
        }

        //if the player clicks on the left mouse button, the attack function will be launched.
        if (Input.GetMouseButtonDown(0) && canAttack == true && attackComboNumber == 1)
        {
            //Play attack animation number 1.
            StartCoroutine(WaitForAnimToFinish(0.45f));
            animator.SetTrigger("attack");
            attackComboNumber += 1;
            //cooldown after the attack.
            canAttack = false;
            StartCoroutine(AttackCooldown(attackCooldown));
        }

        if (Input.GetMouseButtonDown(0) && canAttack == true && attackComboNumber == 2)
        {
            //Play attack animation number 2.
            StartCoroutine(WaitForAnimToFinish(0.55f));
            animator.SetTrigger("attack2");
            attackComboNumber += 1;
            //cooldown after the attack.
            canAttack = false;
            StartCoroutine(AttackCooldown(attackCooldown));
        }

        if (Input.GetMouseButtonDown(0) && canAttack == true && attackComboNumber == 3)
        {
            //Play attack animation number 3.
            StartCoroutine(WaitForAnimToFinish(1f));
            animator.SetTrigger("attack3");
            attackComboNumber += 1;
            //cooldown after the attack.
            canAttack = false;
            StartCoroutine(LastAttackCooldown(lastAttackCooldown));
        }

        if (attackComboNumber == 4)
        {
            attackComboNumber = 1;
        }

        if (health < fullHealth && canRegen)
        {
            print("gained 5 health");
            health += 5;
            canRegen = false;
            StartCoroutine(HealthRegenCooldown(healthRegenCooldown));
        }
    }

    //defining a coroutine for the health regen cooldown.
    private IEnumerator HealthRegenCooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        canRegen = true;
    }

    private IEnumerator WaitForAnimToFinish(float delay)
    {
        yield return new WaitForSeconds(delay);
        Attack();
        print("AHA");
    }

    //defining a coroutine for the attack cooldown.
    private IEnumerator AttackCooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        canAttack = true;
    }
    private IEnumerator LastAttackCooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        canAttack = true;
    }
    
    //defining the attack function
    void Attack()
    {
        ray = new Ray(transform.position, transform.forward);
        attackPosition = ray.origin + ray.direction * attackLength;
        drawAttackGizmo = true;
        Debug.DrawRay(
            transform.position,
            transform.forward * attackLength,
            Color.green,
            2f
        );
        

        //if within the attackLength the raycast hits a gameobject tagged enemy, the enemy will take damage based on the variable : attackDamage
        RaycastHit[] hits = Physics.SphereCastAll(
            ray,
            attackRadius,
            attackLength,
            layersToCheck
        );
        foreach (RaycastHit h in hits)
        {
            EnemyHealth enemyHealth = h.collider.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.health -= attackDamage;
                Debug.Log("Hit enemy via SphereCastAll: " + h.collider.name);
        
                // optional: break if you only want to hit one enemy
                break;
            }
        }
    }
    void OnDrawGizmos()
    {
            if (drawAttackGizmo)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(attackPosition, attackRadius);
            }
    }
}
