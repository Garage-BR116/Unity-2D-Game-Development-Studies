using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage;
    public float speed = 2f;
    public Vector2 direction;
    public float livingTime = 3f;
    public Color initialColor = Color.white;
    public Color finalColor;
    public bool _returning;

    // PlayerCollision
    public float knockbackMultipleForcePerBullet;

    private SpriteRenderer _renderer;
    private Rigidbody2D _rigidbody;
    private float _startingTime;

    void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }
    
    void Start()
    {
        _startingTime = Time.time;
        //Destroy the bullet after some time
        Destroy(gameObject, livingTime);
    }

    void Update()
    {   
        float _timeSinceStarted = Time.time - _startingTime;
        float _percentageCompleted = _timeSinceStarted / livingTime;

        _renderer.color = Color.Lerp(initialColor, finalColor, _percentageCompleted);
    }

    void FixedUpdate()
    {
        Vector2 movement = direction.normalized * speed;
        _rigidbody.velocity = movement;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_returning == false && collision.CompareTag("Player"))
        {
            collision.SendMessageUpwards("AddDamage", damage);

            // Knockback direction based on the bullet's movement direction.
            // Implemented with assistance from ChatGPT.

            float knockbackDirection = direction.x;

            PlayerController player = collision.GetComponentInParent<PlayerController>();

            player.ApplyKnockback(knockbackDirection * knockbackMultipleForcePerBullet);

            Destroy(gameObject);
        }

        if (_returning == true && collision.CompareTag("Enemy"))
        {
            collision.SendMessageUpwards("AddDamage");
            Destroy(gameObject);
        }

    }

    public void AddDamage(bool Bullet)
    {
        if(Bullet)
        {
            _returning = true;
            direction = direction * -1f;
            speed = speed * 2f;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // transform.position = new Vector2( transform.position.x + movement.x, transform.position.y + movement.y );
}
