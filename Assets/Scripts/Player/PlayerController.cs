using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Components;
    private Rigidbody2D _rigidbody;

    // Jump controller
    public float jumpForce;
    public float groundCheckRadius;

    private float knockbackVelocity;
    [SerializeField] private float knockbackDecay = 10f;

    public Transform groundCheck;
    
    public Transform playerInitialPosition;
    public LayerMask groundLayer;

    private bool _isGrounded;

    // Movement;
    public float speed;
    private float _horizontalInput;

    private Vector2 _movement;

    private bool _facingRight = true;

    // Attack;

    private bool _isAttack;
    private bool _keyCodeZ;

    #region Property Encapsulation

    public bool isGrounded
    {
        get { return _isGrounded; }
        set { _isGrounded = value; }
    }

    public bool isAttack
    {
        get { return _isAttack; }
        set { _isAttack = value; }
    }

    public bool keyCodeZ
    {
        get { return _keyCodeZ; }
        set { _keyCodeZ = value; }
    }

    public float horizontalInput
    {
        get { return _horizontalInput; }
        set { _horizontalInput = value; }
    }

    public Vector2 movement
    {
        get { return _movement; }
        set { _movement = value; }
    }

    public Rigidbody2D rigidbody
    {
        get { return _rigidbody; }
        set { _rigidbody = value; }
    }

    #endregion

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Joystick();
    }

    void FixedUpdate()
    {
        // Movement
        if(!_isAttack)
        {
            DirectionMove();
            CheckGround();
        }
    }

    void DirectionMove()
    {
        _movement = new Vector2(horizontalInput, 0f);
        float horizontalVelocity = _movement.normalized.x * speed;

        // Knockback direction based on the bullet's movement direction.
        // Implemented with assistance from ChatGPT.
        knockbackVelocity = Mathf.MoveTowards(
            knockbackVelocity,
            0f,
            knockbackDecay * Time.fixedDeltaTime
        );

        _rigidbody.velocity = new Vector2(
            horizontalVelocity + knockbackVelocity,
            _rigidbody.velocity.y
        );
        
        // _rigidbody.velocity = new Vector2(horizontalVelocity,
        //     _rigidbody.velocity.y);
    }
    public void ApplyKnockback(float force)
    {
        knockbackVelocity += force;
    }

    void Joystick()
    {
        if(!_isAttack)
        {
            D_Pad();
            IsJump();
        }
        OnAttack();
    }

    void D_Pad()
    {
        _movement = new Vector2(horizontalInput, 0f);

        // Flip Character
        if (horizontalInput < 0f && _facingRight) {
            Flip();
        } else if (horizontalInput > 0f && _facingRight == false) {
            Flip();
        }
    }

    void CheckGround()
    {
        // Is grounded?
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, 
            groundCheckRadius, groundLayer);
    }

    void IsJump()
    {
        //Is Jumping?
        if(Input.GetButtonDown("Jump") && _isGrounded)
        {
            _rigidbody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void OnAttack()
    {
        if(_keyCodeZ && _isGrounded && !_isAttack)
        {
            _movement = Vector2.zero;
            _rigidbody.velocity = Vector2.zero;
        }
    }

    private void Flip()
    {
        _facingRight = !_facingRight;
        float localScaleX = transform.localScale.x;
        localScaleX = localScaleX * -1f;
        transform.localScale = new Vector3( localScaleX, transform.localScale.y,
        transform.localScale.z );
    }

    public void ReturnToInitialPosition()
    {
        transform.position = playerInitialPosition.transform.position;
    }
}
