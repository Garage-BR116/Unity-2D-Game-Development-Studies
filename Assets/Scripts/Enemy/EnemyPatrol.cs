using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public int countShoot;
    public float speed = 1f;
    public float wallAware = 0.5f;
    public LayerMask groundLayer;
    public float playerAware = 3f;
    public float aimingTime;
    public float shootingTime;

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private AudioSource _audio;
    private Weapon _weapon;

    // Movement
    private Vector2 _movement;
    private bool _facingRight;
    private bool _isAttacking;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _audio = GetComponent<AudioSource>();
        _weapon = GetComponentInChildren<Weapon>();
    }

    void Start()
    {
        LookDirection();
    }

    void Update()
    {
        FacingDirection();
    }

    private void FixedUpdate()
    {
        OnMove();
    }

    private void LateUpdate()
    {
        _animator.SetBool("Idle", _rigidbody.velocity == Vector2.zero);
    }

    private void Flip()
    {
        _facingRight = !_facingRight;
        float localScaleX = transform.localScale.x;
        localScaleX = localScaleX * -1f;
        transform.localScale = new Vector3( localScaleX, transform.localScale.y,
        transform.localScale.z );
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(_isAttacking == false && collision.CompareTag("Player"))
        {
            StartCoroutine("AimAndShoot");
        }
    }

    private IEnumerator AimAndShoot()
    {
        _isAttacking = true;

        yield return new WaitForSeconds(aimingTime);

        for (int i = 0; i < countShoot; i++)
        {
            _animator.SetTrigger("Shoot");
            
            yield return new WaitForSeconds(shootingTime);
        }
        
        _isAttacking = false; 
    }

    public void CanShoot()
    {
        if (_weapon != null)
        {
            _weapon.Shoot();
            _audio.Play();
        }
    }

    #region Movement

    private void OnMove()
    {
        float horizontalVelocity = speed;

        if (_facingRight == false)
        {
            horizontalVelocity = horizontalVelocity * -1f;   
        }

        if (_isAttacking)
        {
            horizontalVelocity = 0f;    
        }

        _rigidbody.velocity = new Vector2(horizontalVelocity, _rigidbody.velocity.y);
    }

    private void FacingDirection()
    {
        Vector2 direction = Vector2.right;

        Vector3 adjustHeightOfRayCastALittleDown = new Vector3( transform.position.x,
            transform.position.y - 0.025f,
            transform.position.z );

        if (_facingRight == false)
        {
            direction = Vector2.left;
        }

        if (_isAttacking == false)
        {
           if (Physics2D.Raycast(adjustHeightOfRayCastALittleDown, direction, wallAware, groundLayer))
            {
                Flip();
            }
        }
    }

    private void LookDirection(){

        if (transform.localScale.x <0f)
        {
            _facingRight = false;
        } else if (transform.localScale.x > 0f)
        {
            _facingRight = true;
        }
    }

    #endregion

    private void OnEnable()
    {
        _isAttacking = false;
    }
    private void OnDisable()
    {
        StopCoroutine("AimAndShoot");
        _isAttacking = false;
    }

    // private void UpdateTarget()
    // {
    //     /*
    //         { Target } : alcance definido pela distancia entre as variaveis "Min" e "Max";
    //         { Min } : se move para esquerda;
    //         { Max } : se move para direita;
    //     */

    //     // se for a primeira vez, criar target com a menor coordenada;
    //     if (_target == null)
    //     {
    //         _target = new GameObject("Target");
    //         _target.transform.position = new Vector2(minX, transform.position.y);
    //         transform.localScale = new Vector3(-1, 1, 1);
    //         return;
    //     }

    //     // se estivemos posicionado a esquerda, mude o target para a direita;
    //     if (_target.transform.position.x == minX)
    //     {
    //         _target.transform.position = new Vector2(maxX, transform.position.y);
    //         transform.localScale = new Vector3(1, 1, 1);
    //     }

    //     // se estivemos posicionado a direita, mude o target para a esquerda;
    //     else if (_target.transform.position.x == maxX) 
    //     {
    //         _target.transform.position = new Vector2(minX, transform.position.y);
    //         transform.localScale = new Vector3(-1, 1, 1);
    //     }
    // }

    // private IEnumerator PatrolToTarget()
    // {
    //     // Corotina para mover o enimigo;
    //     while(Vector2.Distance(transform.position, _target.transform.position) > 0.05f)
    //     {

    //         _animator.SetBool("Idle", false);

    //         // Se move ate alcançar o Target;
    //         Vector2 direction = _target.transform.position - transform.position;
    //         float xDirection = direction.x;

    //         transform.Translate(direction.normalized * speed * Time.deltaTime);

    //         yield return null;
    //     }

    //     transform.position = new Vector2(_target.transform.position.x, transform.position.y);
    //     UpdateTarget();
        
    //     _animator.SetBool("Idle", true);

    //     _animator.SetTrigger("Shoot");

    //     yield return new WaitForSeconds(waitingTime);
        

    //     Debug.Log("Waited enough, let's update the target and move again");
    //     StartCoroutine("PatrolToTarget");
    // }

}
