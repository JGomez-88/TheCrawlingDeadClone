using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeController : MonoBehaviour
{
    private PlayerControls controls;
    private Vector2 swipeDelta;
    private Vector2 startTouchPostion;
    private bool isSwiping = false;
    private float swipeThreshold = 20f;

    public delegate void OnSwipe(Vector2 direction);
    public event OnSwipe SwipePerformed;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
        controls.Gameplay.SwipeDirection.performed += OnSwipeStart;
        controls.Gameplay.SwipeDirection.canceled += OnSwipeEnd;
    }

    private void OnDisable()
    {
        controls.Gameplay.SwipeDirection.performed -= OnSwipeStart;
        controls.Gameplay.SwipeDirection.canceled -= OnSwipeEnd;
        controls.Gameplay.Disable();
    }
    // Checks the starting postion of the swipe
    private void OnSwipeStart(InputAction.CallbackContext ctx)
    {
        Vector2 delta = ctx.ReadValue<Vector2>();

        if (!isSwiping)
        {
            startTouchPostion = Touchscreen.current.position.ReadValue();
            isSwiping = true;
        }
        swipeDelta += delta;
    }
    // Checks the end postion of the swipe 
    private void OnSwipeEnd(InputAction.CallbackContext ctx)
    {
        if (isSwiping)
        {
            if (swipeDelta.magnitude > swipeThreshold)
            {
                Vector2 swipeDirection = swipeDelta.normalized;
                SwipePerformed?.Invoke(swipeDirection);
            }    
            swipeDelta = Vector2.zero;
            isSwiping = false;
        }
    }
}
