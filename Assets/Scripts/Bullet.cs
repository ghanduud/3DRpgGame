using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 30f;


    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<HealthController>().TakeDamage(damage);
        }
        
        Destroy(gameObject);
    }
}
