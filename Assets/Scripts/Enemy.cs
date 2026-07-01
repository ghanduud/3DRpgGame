using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCoolDown = 1.5f;
    [SerializeField] private float attackDamage = 3f;

    private NavMeshAgent agent;
    private Transform player;

    private bool isAttacking = false;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }


    void Update()
    {

        bool isDead = GetComponent<HealthController>().GetIsDead();
        if(isDead) return;


        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        
        if (player != null && agent != null)
        {


            if (distanceToPlayer > agent.stoppingDistance)
            {
                agent.SetDestination(player.position);
            }
            else
            {
                if (!isAttacking)
                {
                    StartCoroutine(Attack());
                }
            }
        }


        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }


    private IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");


        yield return new WaitForSeconds(0.4f);
        
        player.GetComponent<HealthController>().TakeDamage(attackDamage);


        yield return new WaitForSeconds(attackCoolDown);

        isAttacking = false;
    }
}
