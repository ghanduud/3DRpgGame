using System;
using UnityEngine;

public class PlayerAttackShooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireForce = 1000f;
    [SerializeField] private float fireRate = 0.3f;
    
    
    private float fireTimer = 0f;
    
    private void Update()
    {
        if (gameObject.GetComponent<HealthController>().GetIsDead()) return;




        if (Input.GetMouseButton(0) &&  Time.time > fireTimer)
        {
            Shoot();
            fireTimer = Time.time + fireRate;
        }
    }



    private void Shoot()
    {
        if(bulletPrefab == null || firePoint ==null) return;
        
        
        
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);



        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        
        
        if(rb != null)
            rb.AddForce(firePoint.forward * fireForce);
    }
}
