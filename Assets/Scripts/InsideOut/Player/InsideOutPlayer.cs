using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Movement))]
public class InsideOutPlayer : MonoBehaviour
{
    public Movement movement { get; private set; }

    // Stores player traits
    public Dictionary<string, bool> traits = new Dictionary<string, bool>();
    public bool empowered = false;

    private PlayerControls controls;
    private Vector2 moveInput;
    public Vector2 CurrentInput => moveInput;

    private void Awake()
    {
        movement = GetComponent<Movement>();
        controls = new PlayerControls();
    }
/*
    public void OnEnable()
    {
        controls.Enable();
        controls.Gameplay.MoveDirection.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.MoveDirection.canceled += ctx => moveInput = Vector2.zero;

    }

    public void OnDisable()
    {
        controls.Gameplay.MoveDirection.performed -= ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.MoveDirection.canceled -= ctx => moveInput = Vector2.zero;
        controls.Disable();
    }

    public void Update()
    {
        if (moveInput != Vector2.zero)
        {
            movement.SetDirection(moveInput);
        }
    }
*/
    public void ResetState()
    {
        this.movement.ResetState();
        this.gameObject.SetActive(true);
    }

    public void MoveUp() => movement.SetDirection(Vector2.up);
    public void MoveDown() => movement.SetDirection(Vector2.down);
    public void MoveLeft() => movement.SetDirection(Vector2.left);
    public void MoveRight() => movement.SetDirection(Vector2.right);

}
