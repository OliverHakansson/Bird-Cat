using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Sign : MonoBehaviour
{
    [TextArea(2, 6)] public string message = "This ravine is too deep to cross. You need to find another way around.";
    public TMP_Text textDisplay;     // the TextMeshPro child
    public GameObject textBox;       // the root to show/hide (text + bubble)

    [Header("Interaction")]
    public bool requireInteract = false;   // false = show automatically when near
    public Key interactKey = Key.E;

    private bool playerInRange;

    void Start()
    {
        textDisplay.text = message;
        textBox.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange || !requireInteract) return;

        if (Keyboard.current[interactKey].wasPressedThisFrame)
        {
            textBox.SetActive(!textBox.activeSelf);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerStateMachine>() == null) return;

        playerInRange = true;
        if (!requireInteract) textBox.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerStateMachine>() == null) return;

        playerInRange = false;
        textBox.SetActive(false);
    }

    void OnValidate()
    {
        // updates the preview text in the editor when you edit the message
        if (textDisplay != null) textDisplay.text = message;
    }
}