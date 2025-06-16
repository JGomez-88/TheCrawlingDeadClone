using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class VirusInvadersSpawnManager : MonoBehaviour
{
    [SerializeField]
    private Transform []spawns;

    [SerializeField]
    private GameObject defender;

    [SerializeField]
    private GameObject bigDefender;

    private float spawnCoolDown;

    [SerializeField]
    private float spawnCoolDownDuration;

    [SerializeField]
    private float timeToStartSpawningDuration;

    int amountOfEnemiesToSpawn;
    private enum State
    {
        Idle,
        NormalSpawn
    }
    private State state;
    void Start()
    {
        // Difficulty adjustments
        GameDifficulty difficulty = GlobalSettings.difficulty;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                spawnCoolDownDuration = 1.5f;
                break;
            case GameDifficulty.Normal:
                spawnCoolDownDuration = 1.2f;
                break;
            case GameDifficulty.Hard:
                spawnCoolDownDuration = 1.05f;
                break;
        }
    }

    private void OnEnable()
    {
        VirusInvadersGameManager.instance.gameStarted += () => state = State.NormalSpawn;
        VirusInvadersGameManager.instance.gameOver += () => state = State.Idle;
        state = State.Idle;
        amountOfEnemiesToSpawn = 0;
    }

    private void OnDisable()
    {
        VirusInvadersGameManager.instance.gameStarted -= () => state = State.NormalSpawn;
        VirusInvadersGameManager.instance.gameOver -= () => state = State.Idle;
    }
    void Update()
    {
        switch (state)
        {
            case State.Idle:
                break;
            case State.NormalSpawn:
                NormalSpawnHandler();
                break;
        }
    }

    private void NormalSpawnHandler()
    {
        spawnCoolDown -= Time.deltaTime;
        if (spawnCoolDown <= 0)
        {
            Debug.Log("Start Spawn!");
            if (VirusInvadersGameManager.instance.traits["InternalP"] && VirusInvadersGameManager.instance.roundTimer < 33)
                amountOfEnemiesToSpawn = Random.Range(1, 3);
            else if (VirusInvadersGameManager.instance.roundTimer < 28)
                amountOfEnemiesToSpawn = Random.Range(1, 3);
            else if (VirusInvadersGameManager.instance.roundTimer < 25)
                amountOfEnemiesToSpawn = Random.Range(2, 4);
            else if (VirusInvadersGameManager.instance.roundTimer < 15)
                amountOfEnemiesToSpawn = Random.Range(3, 5);
            else if (VirusInvadersGameManager.instance.roundTimer < 7)
                amountOfEnemiesToSpawn = Random.Range(3, 6);

            for (int i = 0; i < amountOfEnemiesToSpawn; i++)
            {
                Transform spawner = spawns[Random.Range(0, spawns.Length)];
                int coinFlip = Random.Range(0, 2);
                if (VirusInvadersGameManager.instance.bigDefenderCount < VirusInvadersGameManager.instance.maxBigDefenders && VirusInvadersGameManager.instance.roundTimer < 25 && coinFlip == 1)
                {
                    Instantiate(bigDefender, spawner.position, Quaternion.identity);
                    VirusInvadersGameManager.instance.bigDefenderCount++;
                    continue;
                }
                Instantiate(defender, spawner.position, Quaternion.identity);
            }
            spawnCoolDown = spawnCoolDownDuration;
        }
    }
}
