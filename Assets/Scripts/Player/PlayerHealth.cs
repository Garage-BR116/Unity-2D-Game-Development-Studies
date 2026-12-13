using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int totalHealth = 3;

    private int health;
    public SpriteRenderer _renderer;
    public Rigidbody2D _rigidbody;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        health = totalHealth;
    }

    public void AddDamage(int amount)
    {
        health = health - amount;

        // Hit Damage Visual
        StartCoroutine("VisualFeedback");

        // Game Over
        if (health <= 0)
        {
            health = 0;
        }

        Debug.Log("Player got damage. His current health is " + health);
    }

    public void AddHealth(int amount)
    {
        health = health + amount;

        // Max Life;

        if (health > totalHealth)
        {
            health = totalHealth;
        }

        Debug.Log("Player Got some life. His current health is " + health);
    }

    private IEnumerator VisualFeedback()
    {
        _renderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);
        _rigidbody.AddForce(Vector2.left * 2, ForceMode2D.Impulse);

        _renderer.color = Color.white;
    }
}
