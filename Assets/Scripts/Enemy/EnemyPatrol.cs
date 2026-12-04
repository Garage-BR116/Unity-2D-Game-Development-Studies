using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    public float speed = 1f;
    public float minX;
    public float maxX;
    public float waitingTime = 2f;

    private GameObject _target;
    private Animator _animator;
    private Weapon _weapon;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _weapon = GetComponentInChildren<Weapon>();
    }

    void Start()
    {
        UpdateTarget();
        StartCoroutine("PatrolToTarget");
    }

    void Update()
    {
        
    }

    private void UpdateTarget()
    {
        /*
            { Target } : alcance definido pela distancia entre as variaveis "Min" e "Max";
            { Min } : se move para esquerda;
            { Max } : se move para direita;
        */

        // se for a primeira vez, criar target com a menor coordenada;
        if (_target == null)
        {
            _target = new GameObject("Target");
            _target.transform.position = new Vector2(minX, transform.position.y);
            transform.localScale = new Vector3(-1, 1, 1);
            return;
        }

        // se estivemos posicionado a esquerda, mude o target para a direita;
        if (_target.transform.position.x == minX)
        {
            _target.transform.position = new Vector2(maxX, transform.position.y);
            transform.localScale = new Vector3(1, 1, 1);
        }

        // se estivemos posicionado a direita, mude o target para a esquerda;
        else if (_target.transform.position.x == maxX) 
        {
            _target.transform.position = new Vector2(minX, transform.position.y);
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private IEnumerator PatrolToTarget()
    {
        // Corotina para mover o enimigo;
        while(Vector2.Distance(transform.position, _target.transform.position) > 0.05f)
        {

            _animator.SetBool("Idle", false);

            // Se move ate alcançar o Target;
            Vector2 direction = _target.transform.position - transform.position;
            float xDirection = direction.x;

            transform.Translate(direction.normalized * speed * Time.deltaTime);

            yield return null;
        }

        Debug.Log("Target reached");
        transform.position = new Vector2(_target.transform.position.x, transform.position.y);
        UpdateTarget();
        
        _animator.SetBool("Idle", true);

        _animator.SetTrigger("Shoot");

        Debug.Log("Waiting for " + waitingTime + " seconds");
        yield return new WaitForSeconds(waitingTime);
        

        Debug.Log("Waited enough, let's update the target and move again");
        StartCoroutine("PatrolToTarget");
    }

    public void CanShoot()
    {
        if (_weapon != null)
        {
            _weapon.Shoot();
        }
    }
}
