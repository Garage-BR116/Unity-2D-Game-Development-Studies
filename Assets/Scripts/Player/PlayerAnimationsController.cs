using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationsController : MonoBehaviour
{
    public PlayerController playerController;

    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _audio;
    
    // LongIndle Anim;
    private float _longIdleTime = 5f;
    private float _longIdleTimer;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        _animator = GetComponent<Animator>();
        _audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        IsAttack();
    }

    void LateUpdate()
    {
        _animator.SetBool("Idle", playerController.movement == Vector2.zero);
        _animator.SetBool("IsGrounded", playerController.isGrounded);
        _animator.SetFloat("VerticalVelocity", playerController.rigidbody.velocity.y);

        // Long Idle
        IsInactiveThenActiveItLongIdleAnim();
    }

    void IsAttack()
    {
        if(_animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            playerController.isAttack = true;
        } else 
        {
            playerController.isAttack = false;
        }

        if (playerController.keyCodeZ)
        {
            // Consome o comando imediatamente
            playerController.keyCodeZ = false;

            // Só executa se estiver no chão e não estiver atacando
            if (playerController.isGrounded && !playerController.isAttack)
            {
                _animator.SetTrigger("Attack");
                _audio.Play();
            }
        }
    }

    #region Game Feel
    
    void IsInactiveThenActiveItLongIdleAnim()
    {
        if(_animator.GetCurrentAnimatorStateInfo(0).IsTag("Idle"))
        {
            _longIdleTimer += Time.deltaTime;
            if (_longIdleTimer >= _longIdleTime)
            {
                _animator.SetTrigger("LongIdle");
            }

        } else {
            _longIdleTimer = 0f;
        }
    }
    #endregion
}
