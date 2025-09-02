using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Teleport : MonoBehaviour
{
    public Transform destination;
    public InsideOutPlayer larva;
    public Button requiredButton; 

    private bool buttonPressed = false;

    private void Start()
    {
        // Add listener to track button state
        if (requiredButton != null)
        {
            requiredButton.onClick.AddListener(() => StartCoroutine(ButtonPressed()));
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.layer == 6 && this.larva.empowered == true && buttonPressed)
        {
            Vector3 position = other.transform.position;
            position.x = this.destination.position.x;
            position.y = this.destination.position.y;
            other.transform.position = position;

            buttonPressed = false;
        }
    }

    // Coroutine to track button press state
    private IEnumerator ButtonPressed()
    {
        buttonPressed = true;
        yield return new WaitForSeconds(0.1f); // Small delay to ensure OnTriggerStay detects it
        buttonPressed = false;
    }
}