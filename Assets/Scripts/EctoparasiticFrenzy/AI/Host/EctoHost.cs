using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EctoHost : EctoAI
{
    [Header("Movement")]
    public float moveSpeed;
    public float infectedMoveSpeed;

    #region States
    public EctoHostStateMachine stateMachine;
    public EctoHostNormalState normalState { get; private set; }
    public EctoHostInfectedState infectedState { get; private set; }
    #endregion


    // Start is called before the first frame update

    private void Awake()
    {
        
        stateMachine = new EctoHostStateMachine();
        normalState = new EctoHostNormalState(this, stateMachine);
        infectedState = new EctoHostInfectedState(this, stateMachine);
    }
    protected override void Start()
    {
        // Difficulty adjustments
        GameDifficulty difficulty = GlobalSettings.difficulty;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                if (CompareTag("Caterpillar"))
                {
                    moveSpeed = 1f;
                    infectedMoveSpeed = 3f;
                }
                else if (CompareTag("Beetle"))
                {
                    moveSpeed = 4f;
                    infectedMoveSpeed = 6f;
                }
                else if (CompareTag("Aphid"))
                {
                    moveSpeed = 6f;
                    infectedMoveSpeed = 8f;
                }
                break;
            case GameDifficulty.Normal:
                if (CompareTag("Caterpillar"))
                {
                    moveSpeed = 2f;
                    infectedMoveSpeed = 4f;
                }
                else if (CompareTag("Beetle"))
                {
                    moveSpeed = 5f;
                    infectedMoveSpeed = 7f;
                }
                else if (CompareTag("Aphid"))
                {
                    moveSpeed = 7f;
                    infectedMoveSpeed = 9f;
                }
                break;
            case GameDifficulty.Hard:
                if (CompareTag("Caterpillar"))
                {
                    moveSpeed = 3f;
                    infectedMoveSpeed = 5f;
                }
                else if (CompareTag("Beetle"))
                {
                    moveSpeed = 6f;
                    infectedMoveSpeed = 8f;
                }
                else if (CompareTag("Aphid"))
                {
                    moveSpeed = 7.75f;
                    infectedMoveSpeed = 10f;
                }
                break;
        }

        base.Start();
        stateMachine.Initialize(normalState);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();
        
    }

    public void Infected()
    { 
        // Debug.Log("Correct Host");
        GameObject newEgg = Instantiate(player.eggPrefab, transform.position, Quaternion.Euler(0, 0, 90), this.transform);
        newEgg.transform.position = new Vector2(player.playerOvipositor.transform.position.x, transform.position.y + 0.05f);
        stateMachine.ChangeState(infectedState);
        if (tag == "Caterpillar")
        {
            EctoGameManager.instance.caterpillarsInfected += 1;
        }
        if (tag == "Aphid")
        {
            EctoGameManager.instance.aphidsInfected += 1;
        }
        if (tag == "Beetle")
        {
            EctoGameManager.instance.beetlesInfected += 1;
        }
    }

    
    


}
