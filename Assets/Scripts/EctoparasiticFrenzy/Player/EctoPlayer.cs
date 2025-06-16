using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class EctoPlayer : MonoBehaviour
{
    public Animator anim {  get; private set; }

    public AudioSource audioSource { get; private set; }

    [Header("Sound Effects")]
    public AudioClip stunnedSFX;
    public AudioClip infectSFX;

    public Camera cam;
    [Header("Infection Info")]
    [SerializeField] private float infectionRadius;
    public GameObject eggPrefab;
    public bool canInfect;

    [Header("Ovipositor")]
    public Transform playerOvipositor;

    public EctoPlayerNormalState normalState {  get; private set; }
    public EctoPlayerStunnedState stunnedState { get; private set; }

    public EctoPlayerAttackState attackState { get; private set; }

    public EctoPlayerStateMachine stateMachine;

    
    public Dictionary<string, bool> traits = new Dictionary<string, bool>();

    private void Awake()
    {
        stateMachine = new EctoPlayerStateMachine();
        normalState = new EctoPlayerNormalState(this, stateMachine, "Idle");
        stunnedState = new EctoPlayerStunnedState(this, stateMachine, "Stunned");
        attackState = new EctoPlayerAttackState(this, stateMachine, "Attack");
    }
    private void Start()
    {
        
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        stateMachine.Initialize(normalState);
        
    }

    private void OnEnable()
    {
        canInfect = true;
        EctoGameManager.instance.gameOver += () => stateMachine.ChangeState(normalState);
        //stateMachine.Initialize(normalState);
    }
    private void OnDisable()
    {
        EctoGameManager.instance.gameOver -= () => stateMachine.ChangeState(normalState);

    }
    private void Update()
    {
        stateMachine.currentState.Update();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(playerOvipositor.transform.position, infectionRadius);
    }

    public void CollisionHandler()
    {
        Collider2D collider = Physics2D.OverlapCircle(playerOvipositor.transform.position, infectionRadius);
        
        EctoHost host = collider?.GetComponent<EctoHost>();

        if (host != null && Input.GetKeyDown(KeyCode.Mouse0) && canInfect)
        {
            Debug.Log("Hit!");
            stateMachine.ChangeState(attackState);

            if (host.tag == "Caterpillar")
            {
                if (traits["Idio"]) EctoGameManager.instance.score += 2;
                else EctoGameManager.instance.score += 1;
            }
            if (host.tag == "Aphid")
            {
                if (traits["Idio"]) EctoGameManager.instance.score += 4;
                else EctoGameManager.instance.score += 3;
            }
            if (host.tag == "Beetle")
            {
                if (traits["Idio"]) EctoGameManager.instance.score += 3;
                else EctoGameManager.instance.score += 2;
            }


            StartCoroutine(AttackCoolDown());
            host.Infected();
            audioSource.clip = infectSFX;

            audioSource.Play();
        }
    }

    public void MovementHandler()
    {
        if (!EctoGameManager.isPaused)
        {
            Vector2 pos = cam.ScreenToWorldPoint(Input.mousePosition);
            playerOvipositor.transform.position = new Vector2(playerOvipositor.transform.position.x, pos.y);

            if (playerOvipositor.transform.position.y < -6)
                playerOvipositor.transform.position = new Vector2(playerOvipositor.transform.position.x, -6f);
            else if (playerOvipositor.transform.position.y > 3.5f)
            {
                playerOvipositor.transform.position = new Vector2(playerOvipositor.transform.position.x, 3.5f);
            }
        }
    }

    public IEnumerator AttackCoolDown()
    {
        canInfect = false;
        yield return new WaitForSeconds(0.2f);
        canInfect = true;
    }

    public void ChangeToNormalState() 
    {
        anim.SetBool("Attack", false);
        stateMachine.ChangeState(normalState); 
    }
}
