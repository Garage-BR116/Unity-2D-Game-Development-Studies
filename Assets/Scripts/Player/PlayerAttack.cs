using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerController _playerController;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(_playerController.isAttack == true)
        {
            if (collision.CompareTag("Enemy"))
            {
                collision.SendMessageUpwards("AddDamage");
            }

            if (collision.CompareTag("Big Bullet"))
            {
                collision.SendMessageUpwards("AddDamage", true);
            }

            if (collision.CompareTag("Small Bullet"))
            {
                collision.SendMessageUpwards("AddDamage", false);
            }
        }
    }
}
