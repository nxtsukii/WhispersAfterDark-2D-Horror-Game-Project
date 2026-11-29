using UnityEngine;

public class GateInteraction : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private DialogueUI dialogueUI;

    [SerializeField]
    private DialogueUI.DialogueLine[] dialogueLines;

    private bool playerInRange;

    private void Update()
    {
        if (playerInRange &&
            dialogueUI.CanInteract &&
            Input.GetKeyDown(KeyCode.E))
        {
            dialogueUI.ShowConversation(dialogueLines);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}