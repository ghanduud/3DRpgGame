using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Animator animator;
    
    [SerializeField] private Image healthBarFill;

    private float currentHealth;


    private bool isDead = false;
    private Collider col;
    
    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        col = GetComponent<Collider>();
    }


    private void Update()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = GetHealthPercentage();
    }


    public void TakeDamage(float damage)
    {
        if(isDead) return;
        
        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        Debug.Log(currentHealth);

        if (animator)
        {
            animator.SetTrigger("Hit");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    
    public void TakeHealth(float healAmount)
    {
        if(isDead) return;
        
        currentHealth += healAmount;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        Debug.Log(currentHealth);
    }


    private void Die()
    {
        if (isDead) return;
        
        isDead = true;

        if (col != null)
            col.enabled = false;

        if (animator)
        {
            animator.SetTrigger("Die");
        }

        StartCoroutine(DestroyCharacter());
    }


    private IEnumerator DestroyCharacter()
    {
        yield return new WaitForSeconds(3f);
        
        Destroy(gameObject);
    }


    public bool GetIsDead()
    {
        return isDead;
    }



    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
}
