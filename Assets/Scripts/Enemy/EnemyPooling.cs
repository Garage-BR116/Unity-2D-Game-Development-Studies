using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPooling : MonoBehaviour
{
    public GameObject prefabEnemy;
    public int amountSpawm = 10;
    public int instantiateGap = 5;

    private int totalEnemiesSpawned = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        InitializePool();
        InvokeRepeating("GetEnemyFromPool", 1f, instantiateGap);
    }

    private void InitializePool()
    {
        for ( int i = 0; i < amountSpawm; i++ )
        {
            AddEnemyPool();
        }
    }

    private void AddEnemyPool()
    {
        GameObject enemy = Instantiate(prefabEnemy, this.transform.position,
            Quaternion.identity, this.transform);

        enemy.SetActive(false);
    }

    private GameObject GetEnemyFromPool()
    {
        
        if (totalEnemiesSpawned >= amountSpawm)
        {
            CancelInvoke("GetEnemyFromPool");
            return null;
        }
        
        GameObject enemy = null;

        for ( int i = 0; i < transform.childCount; i++ )
        {
            if(!transform.GetChild(i).gameObject.activeSelf)
            {
                enemy = transform.GetChild(i).gameObject;
                break;
            }
        }

        if (enemy == null)
        {
            AddEnemyPool();
            enemy = transform.GetChild(transform.childCount - 1).gameObject;
        }

        totalEnemiesSpawned++;

        enemy.transform.position = this.transform.position;
        enemy.SetActive(true);
        return enemy;
    }
}
