using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LL_OvipositorController : MonoBehaviour
{
    public float swaySpeed = 2f;
    public float lungeDistance = 550f;
    public float lungeSpeed = 400f;
    private bool isLunging = false;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private PlayerControls controls;
    private bool tapDected = false;

    private bool gameStarted = false;
    private Coroutine currentLunge;

    private float swayAngle = 0f;
    private float swayTimer = 0f;

    private Animator waspAnimator;

    private void Awake()
    {
        controls = new PlayerControls();
    }
    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        waspAnimator = FindObjectOfType<LL_UIManager>().waspAnimator;
    }
    private void OnEnable()
    {
        controls.Gameplay.Enable();
        controls.Gameplay.TapScreen.performed += OnTapScreen;
    }

    private void OnDisable()
    {
        controls.Gameplay.TapScreen.performed -= OnTapScreen;
        controls.Gameplay.Disable();
    }

    void Update()
    {
        // Always update the swaying if not lunging
        if (!isLunging)
        {
            Sway();
        }
    }

    private void OnTapScreen(InputAction.CallbackContext ctx)
    {
        if (gameStarted && !isLunging)
        {
            if (currentLunge != null)
            {
                StopCoroutine(currentLunge);
            }
            currentLunge = StartCoroutine(Lunge());
        }
    }    
    void Sway()
    {
        swayTimer += Time.deltaTime * swaySpeed;
        swayAngle = Mathf.Sin(swayTimer) * 70f;
        transform.rotation = Quaternion.Euler(0, 0, swayAngle);
    }

    IEnumerator Lunge()
    {
        isLunging = true;
        FindObjectOfType<LL_UIManager>().PlayLungeSound();
        waspAnimator.SetTrigger("Extend");

        // Freeze the current swaying rotation
        Quaternion initialRotation = transform.rotation;
        Vector3 targetPosition = originalPosition + transform.up * -lungeDistance;

        // Lunge forward
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, lungeSpeed * Time.deltaTime);
            transform.rotation = initialRotation;
            yield return null;
        }

        yield return new WaitForSeconds(0.1f); // Short pause before retracting

        waspAnimator.SetTrigger("Retract");

        // Retract back to the original position
        while (Vector3.Distance(transform.position, originalPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, lungeSpeed * Time.deltaTime);
            transform.rotation = initialRotation; 
            yield return null;
        }

        waspAnimator.SetTrigger("Finished");
        // Restore rotation to the last calculated sway angle
        transform.rotation = Quaternion.Euler(0, 0, swayAngle);

        isLunging = false;
        currentLunge = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("LL_Larva"))
        {
            LL_Larva larva = collision.GetComponent<LL_Larva>();
            if (larva != null && !larva.IsInfected())
            {
                larva.Infect();
                FindObjectOfType<LL_UIManager>().AddScore();

                // Retract upon successful infection
                if (currentLunge != null)
                {
                    StopCoroutine(currentLunge);
                }
                currentLunge = StartCoroutine(Retract());
            }
        }
    }

    IEnumerator Retract()
    {
        isLunging = true;
        waspAnimator.SetTrigger("Retract");

        // Freeze the current swaying rotation
        Quaternion initialRotation = transform.rotation;

        // Retract back to the original position
        while (Vector3.Distance(transform.position, originalPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, lungeSpeed * Time.deltaTime);
            transform.rotation = initialRotation;
            yield return null;
        }

        waspAnimator.SetTrigger("Finished");
        transform.rotation = Quaternion.Euler(0, 0, swayAngle);
        isLunging = false;
        currentLunge = null;
    }

    // Resets the ovipositor's transform and swaying state
    void ResetOvipositorState()
    {
        // Stop any ongoing coroutine
        if (currentLunge != null)
        {
            StopCoroutine(currentLunge);
            currentLunge = null;
        }
        isLunging = false;

        // Reset transform to original values
        transform.position = originalPosition;
        transform.rotation = originalRotation;

        // Reset swaying variables
        swayTimer = 0f;
        swayAngle = 0f;

        // Optionally, reset animator state if needed
        waspAnimator.SetTrigger("Finished");
    }

    public void StartGame()
    {
        // Reset the ovipositor state upon game start
        ResetOvipositorState();

        // Enable the collider and start the game logic
        GetComponent<Collider2D>().enabled = true;
        gameStarted = true;
    }

    public void EndGame()
    {
        // In EndGame, only disable interactions to prevent mid-action problems
        if (currentLunge != null)
        {
            StopCoroutine(currentLunge);
            currentLunge = null;
        }
        GetComponent<Collider2D>().enabled = false;
        gameStarted = false;
        // Do not reset the transform here; leave that for StartGame
    }
}
