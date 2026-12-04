using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject shooter;

    private Transform _firePoint;

    void Awake()
    {
        _firePoint = transform.Find("FirePoint");
    }

    void Start()
    {
        // Invoke("Shoot", 1f);
    }

    void Update()
    {
        
    }

    public void Shoot()
    {
        if(bulletPrefab != null && _firePoint != null)
        {
            if (shooter == null)
            {
                Debug.LogWarning("Weapon: Shooter não foi definido!");
                return;
            }
            
            GameObject myBullet = Instantiate(bulletPrefab, _firePoint.position, Quaternion.identity) as GameObject;

            Bullet bulletComponent = myBullet.GetComponent<Bullet>();

            if (shooter.transform.localScale.x <0f)
            {
                // Left
                bulletComponent.direction = Vector2.left; // New Vector(-1f, 0f)
            } 
            else
            {
                // Right
                bulletComponent.direction = Vector2.right; // New Vector(1f, 0f)
            }
        }
    }
}
