
using System;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;

    private DialogueLine[] currentLines;
    private int currentIndex;
    private int lastInputFrame = -1;

    private Action onComplete;

    public bool IsOpen { get; private set; }

    private bool interactionLocked;
    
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
        if (IsOpen &&
            Input.GetKeyDown(KeyCode.E) &&
            Time.frameCount != lastInputFrame)
        {
            lastInputFrame = Time.frameCount;
            AdvanceDialogue();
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

        speakerName.text = line.speaker;
        speakerName.gameObject.SetActive(
            !string.IsNullOrEmpty(line.speaker));

        dialogueText.text = line.message;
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
        IsOpen = false;
        dialoguePanel.SetActive(false);

        Action completed = onComplete;
        onComplete = null;

        completed?.Invoke();
    }
}