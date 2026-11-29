
using System;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Typewriter Settings")]
    [SerializeField, Min(0f)]
    private float charactersPerSecond = 45f;

    private DialogueLine[] currentLines;
    private int currentIndex;
    private int lastInputFrame = -1;

    private Action onComplete;

    private bool interactionLocked;

    // Typewriter state.
    private bool isTyping;
    private int totalCharacters;
    private float revealedCharacters;

    public bool IsOpen { get; private set; }

    public bool CanInteract =>
        !interactionLocked &&
        !IsOpen &&
        Time.frameCount != lastInputFrame;

    public void SetInteractionLocked(bool locked)
    {
        interactionLocked = locked;
    }

    [Serializable]
    public class DialogueLine
    {
        public string speaker;

        [TextArea(2, 4)]
        public string message;

        public DialogueLine(string speaker, string message)
        {
            this.speaker = speaker;
            this.message = message;
        }
    }

    private void Awake()
    {
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (!IsOpen)
        {
            return;
        }

        // Handle dialogue input.
        if (Input.GetKeyDown(KeyCode.E) &&
            Time.frameCount != lastInputFrame)
        {
            lastInputFrame = Time.frameCount;

            if (isTyping)
            {
                FinishTyping();
            }
            else
            {
                AdvanceDialogue();
            }

            return;
        }

        // Continue revealing the current message.
        if (isTyping)
        {
            UpdateTypewriter();
        }
    }

    public void ShowMessage(string message)
    {
        ShowConversation(new DialogueLine[]
        {
            new DialogueLine("", message)
        });
    }

    public void ShowConversation(
        DialogueLine[] lines,
        Action completed = null)
    {
        if (IsOpen || lines == null || lines.Length == 0)
            return;

        currentLines = lines;
        currentIndex = 0;
        onComplete = completed;

        lastInputFrame = Time.frameCount;
        IsOpen = true;

        dialoguePanel.SetActive(true);

        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        DialogueLine line = currentLines[currentIndex];

        // Display the speaker name immediately.
        speakerName.text = line.speaker;

        speakerName.gameObject.SetActive(
            !string.IsNullOrEmpty(line.speaker)
        );

        // Prepare the complete dialogue text.
        dialogueText.text = line.message;

        dialogueText.maxVisibleCharacters = int.MaxValue;
        dialogueText.ForceMeshUpdate();

        totalCharacters = dialogueText.textInfo.characterCount;
        revealedCharacters = 0f;

        // A speed of zero disables the typewriter effect.
        if (charactersPerSecond <= 0f ||
            totalCharacters == 0)
        {
            FinishTyping();
            return;
        }

        // Hide all message characters initially.
        dialogueText.maxVisibleCharacters = 0;
        isTyping = true;
    }

    private void UpdateTypewriter()
    {
        revealedCharacters +=
            charactersPerSecond * Time.unscaledDeltaTime;

        dialogueText.maxVisibleCharacters = Mathf.Min(
            Mathf.FloorToInt(revealedCharacters),
            totalCharacters
        );

        if (dialogueText.maxVisibleCharacters >= totalCharacters)
        {
            FinishTyping();
        }
    }

    private void FinishTyping()
    {
        dialogueText.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
    }

    private void AdvanceDialogue()
    {
        currentIndex++;

        if (currentIndex < currentLines.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            CloseDialogue();
        }
    }

    private void CloseDialogue()
    {
        isTyping = false;
        IsOpen = false;

        dialoguePanel.SetActive(false);

        Action completed = onComplete;
        onComplete = null;

        completed?.Invoke();
    }
}