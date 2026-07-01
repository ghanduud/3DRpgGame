using System;
using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Animator animator; 
    
    private BoxCollider boxCollider;
    private HealthController healthController;
    
    

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        healthController = GetComponent<HealthController>();
    }


    void Update()
    {
        if(healthController.GetIsDead()) return;
        
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }


    private void Attack()
    {
        if(animator != null)
            animator.SetTrigger("Attack");

        StartCoroutine(AttackRoutine());
    }


    private IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(0.2f);

        boxCollider.enabled = true;

        yield return new WaitForSeconds(0.1f);

        boxCollider.enabled = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<HealthController>().TakeDamage(10f);
        }
    }
}
