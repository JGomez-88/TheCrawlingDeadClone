using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.VFX;

public class EctoSpawnManager : MonoBehaviour
{
    public Transform[] spawners;
    public GameObject[] enemies;

    [SerializeField] private float spawnRate;
    [SerializeField] private float antSpawnRate = 2f;
    [SerializeField] private GameObject antPrefab;


    void Start()
    {
        EctoGameManager.instance.gameStarted += StartSpawning;
        EctoGameManager.instance.gameOver += StopSpawning;

    }

    private void OnEnable()
    {
        
    }

    private void StartSpawning()
    {
        StartCoroutine("SpawnHandler");
        StartCoroutine("AntSpawner");
    }
    private void StopSpawning()
    {
        StopCoroutine("SpawnHandler");
        StopCoroutine("AntSpawner");
    }

    IEnumerator SpawnHandler()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);
            if (EctoGameManager.instance.currentEnemyCount < EctoGameManager.instance.maximumEnemies)
            {
                Transform spawner = spawners[Random.Range(0, spawners.Length)];
                int amountOfEnemiesToSpawn = Random.Range(1, 3);
                for (int i = 0; i < amountOfEnemiesToSpawn; i++)
                {
                    Transform tempSpawner = spawner;
                    while (tempSpawner == spawner)
                        tempSpawner = spawners[Random.Range(0, spawners.Length)];

                    EctoGameManager.instance.currentEnemyCount++;
                    Instantiate(enemies[Random.Range(0, enemies.Length)], new Vector3(tempSpawner.position.x, tempSpawner.position.y, 0), Quaternion.identity);
                    spawner = tempSpawner;
                }

            }
        }
    }

    IEnumerator AntSpawner()
    {
        while (true)
        {
            yield return new WaitForSeconds(antSpawnRate);

            if (EctoGameManager.instance.currentAntCount < EctoGameManager.instance.maxAnts)
            {
                Transform antSpawner = spawners[Random.Range(0, spawners.Length)];
                GameObject ant = Instantiate(antPrefab, antSpawner.position, Quaternion.identity);
                EctoGameManager.instance.currentAntCount++;
                
                Debug.Log("Ant spawned! Current ants: " + EctoGameManager.instance.currentAntCount);

            }


        }
    }
}
