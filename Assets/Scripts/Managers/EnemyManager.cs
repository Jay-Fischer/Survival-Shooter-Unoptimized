using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemyManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public EnemyHealth enemy;
    public int amount;
    public float spawnTime = 3f;
    public Transform[] spawnPoints;

    Queue<EnemyHealth> enemies = new Queue<EnemyHealth>();

    void Start ()
    {
        for (int i = 0; i < amount; i++)
        {
            var b = Instantiate(enemy);
            b.SetPool(this);
            b.gameObject.SetActive(false);
        }
        InvokeRepeating ("Spawn", spawnTime, spawnTime);
    }

    void Spawn ()
    {
        if(playerHealth.currentHealth <= 0f)
        {
            return;
        }

        if(enemies.Count > 0)
        {
            var current = enemies.Dequeue();
            current.gameObject.SetActive(true);
            int spawnPointIndex = Random.Range(0, spawnPoints.Length);

            current.transform.position = spawnPoints[spawnPointIndex].position;
        }
    }

    public void AddToQueue(EnemyHealth e)
    {
        enemies.Enqueue(e);
    }
}
