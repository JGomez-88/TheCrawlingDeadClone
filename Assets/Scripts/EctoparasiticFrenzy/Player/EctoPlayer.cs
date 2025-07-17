using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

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
    
    private PlayerControls controls;
    private Vector2 verticalDrag;
    private Vector2 mousePos;

    private void Awake()
    {
        controls = new PlayerControls();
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
        controls.Enable();

        controls.Gameplay.VerticalDrag.performed += ctx => verticalDrag = ctx.ReadValue<Vector2>();
        controls.Gameplay.VerticalDrag.canceled += ctx => verticalDrag = Vector2.zero;
        controls.Gameplay.AimPosition.performed += ctx => mousePos = ctx.ReadValue<Vector2>();

        canInfect = true;
        EctoGameManager.instance.gameOver += () => stateMachine.ChangeState(normalState);
        //stateMachine.Initialize(normalState);
    }
    private void OnDisable()
    {
        controls.Disable();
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
        if (EctoGameManager.isPaused) return;

        // Touch input
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            float deltaY = verticalDrag.y;
            MoveOvipositor(deltaY * Time.deltaTime * 5f); // You can tweak sensitivity here
        }
        else
        {
            // Mouse input
            Vector2 worldPos = cam.ScreenToWorldPoint(mousePos);
            Vector2 current = playerOvipositor.position;
            current.y = Mathf.Clamp(worldPos.y, -6f, 3.5f);
            playerOvipositor.position = current;
        }
    }
    private void MoveOvipositor(float deltaY)
    {
        Vector2 newPos = playerOvipositor.position;
        newPos.y += deltaY;
        newPos.y = Mathf.Clamp(newPos.y, -6f, 3.5f);
        playerOvipositor.position = newPos;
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
    // possible function for an attack button for mobile
    public void OnAttackButtonPressed()
    {
        if (!canInfect) return;

        Collider2D collider = Physics2D.OverlapCircle(playerOvipositor.position, infectionRadius);
        EctoHost host = collider?.GetComponent<EctoHost>();

        if (host != null)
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

}
