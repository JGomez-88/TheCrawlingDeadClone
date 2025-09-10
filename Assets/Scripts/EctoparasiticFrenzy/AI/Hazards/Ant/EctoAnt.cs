using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoAnt : EctoAI, EctoHazardDamage
{
    [Header("Movement")]
    public float patrolMoveSpeed;
    public float attackMoveSpeed;

    public EctoHazardStateMachine stateMachine;
    public EctoAntPatrolState patrolState;
    public EctoAntAttackState attackState;
    public EctoAntFleeState fleeState;

    private void Awake()
    {
        stateMachine = new EctoHazardStateMachine();
        patrolState = new EctoAntPatrolState(this, stateMachine, this);
        attackState = new EctoAntAttackState(this, stateMachine, this);
        fleeState = new EctoAntFleeState(this, stateMachine, this);
    }
    protected override void Start()
    {
        // Difficulty adjustments
        GameDifficulty difficulty = GlobalSettings.difficulty;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                patrolMoveSpeed = 3f;
                attackMoveSpeed = 5f;
                break;
            case GameDifficulty.Normal:
                patrolMoveSpeed = 5f;
                attackMoveSpeed = 9f;
                break;
            case GameDifficulty.Hard:
                patrolMoveSpeed = 8f;
                attackMoveSpeed = 13f;
                break;
        }

        base.Start();
        stateMachine.Initialize(patrolState);
    }

    protected override void Update()
    {
        if (transform.position.x < -17f || transform.position.x > 17)
        {
            if (EctoGameManager.instance != null)
            {
                EctoGameManager.instance.currentAntCount = Mathf.Max(0, EctoGameManager.instance.currentAntCount - 1);
            }
            Destroy(gameObject);
            return;
        }
        if (stateMachine != null && stateMachine.currentState != null)
        {
            stateMachine.currentState.Update();
        }
    }

    public void HazardDamage()
    {
        player.stateMachine.ChangeState(player.stunnedState);
        Debug.Log("hit Player!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            stateMachine.ChangeState(fleeState);
            if (!EctoGameManager.isPaused)
            {
                HazardDamage();
                EctoGameManager.instance.antsHit += 1;
                EctoGameManager.instance.score -= 3;
            }
        }
        
    }



}
