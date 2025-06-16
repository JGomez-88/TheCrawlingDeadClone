using UnityEngine;
using TMPro;

public class InputHandler : MonoBehaviour
{
    public TMP_InputField inputField;
    public string savedText = "";

    void Start()
    {
        if (inputField != null)
        {
            // Listen for every character typed
            inputField.onValueChanged.AddListener(OnTextChanged);
        }
    }

    void OnTextChanged(string newText)
    {
        savedText = newText;
    }

    public void SetPlaceholderText(string newText)
    {
        TextMeshProUGUI placeholder = inputField.placeholder as TextMeshProUGUI;
        if (placeholder != null)
        {
            placeholder.text = newText;
        }
    }

    public bool IsFocusedOnInput()
    {
        return inputField.isFocused;
    }
}
