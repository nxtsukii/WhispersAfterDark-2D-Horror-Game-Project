
using System.Collections;
using UnityEngine;

public class StoryController : MonoBehaviour
{
    public enum StoryStage
    {
        Opening,
        OldSideGate,
        Exploring,
        FountainScare,
        SearchingNecklace,
        NecklaceCutscene,
        HeadingToEntrance,
        Ending,
        Complete,
        HearingNoise,
        ApproachingFountain
    }

    [Header("System References")]
    [SerializeField] private CutsceneManager cutsceneManager;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private ScreenFade screenFade;

    [Header("Audio")]
    [SerializeField]
    private CourtyardAudioController audioController;

    [Header("Story Progress")]
    [SerializeField] private StoryStage currentStage =
        StoryStage.Opening;

    public StoryStage CurrentStage => currentStage;

    [Header("Cutscene Formations")]
    [SerializeField] private CutsceneFormation openingFormation;

    [Header("Opening Dialogue")]
    [SerializeField]
    private DialogueUI.DialogueLine[] openingDialogue;

    [Header("Old Side Gate Dialogue")]
    [SerializeField]
    private DialogueUI.DialogueLine[] gateDialogue;

    [Header("Camera Reference")]
    [SerializeField] private CameraFollowShake cameraFollowShake;

    [Header("Trigger 1 - Fountain Noise")]
    [SerializeField] private float noiseShakeDuration = 0.15f;
    [SerializeField] private float noiseShakeStrength = 0.04f;
    [SerializeField] private float noisePostShakeDelay = 0.6f;

    [SerializeField]
    private DialogueUI.DialogueLine[] beforeScareDialogue;

    [Header("Trigger 2 - Rat Scare")]
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeStrength = 0.08f;
    [SerializeField] private float postShakeDelay = 0.6f;

    [SerializeField]
    private DialogueUI.DialogueLine[] afterScareDialogue;

    [Header("Necklace Discovery")]
    [SerializeField]
    private CutsceneFormation necklaceFormation;

    [SerializeField]
    private DialogueUI.DialogueLine[] necklaceDialogue;

    [Header("School Entrance")]
    [SerializeField]
    private DialogueUI.DialogueLine[] entranceBlockedDialogue;

    [Header("Ending Sequence")]
    [SerializeField]
    private DialogueUI.DialogueLine[] endingDialogue;

    [SerializeField] private GameObject endingText;

    [SerializeField] private float endingFadeDuration = 1.5f;
    [SerializeField] private float endingDialogueDelay = 0.8f;
    [SerializeField] private float endingTextDelay = 1.5f;

    private IEnumerator Start()
    {
        if (openingDialogue == null ||
            openingDialogue.Length == 0 ||
            gateDialogue == null ||
            gateDialogue.Length == 0)
        {
            Debug.LogError("Opening dialogue is not configured.");
            yield break;
        }

        yield return PlayOpening();
    }

    private IEnumerator PlayOpening()
    {
        currentStage = StoryStage.Opening;

        // Lock movement and interactions.
        if (!cutsceneManager.BeginCutscene(false))
        {
            yield break;
        }

        // Begin with a completely black screen.
        screenFade.SetAlpha(1f);

        // Opening conversation.
        dialogueUI.ShowConversation(openingDialogue);

        // Wait until the conversation finishes.
        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        currentStage = StoryStage.OldSideGate;

        // Position all four characters while the screen is black.
        cutsceneManager.ApplyFormation(openingFormation);

        // Make the friends appear.
        cutsceneManager.SetFriendsVisible(true);

        yield return new WaitForSecondsRealtime(0.3f);

        // Start the nighttime ambience.
        if (audioController != null)
            audioController.StartAmbience();

        // Reveal the Courtyard.
        yield return screenFade.FadeTo(0f, 1.2f);

        // Old Side Gate conversation.
        dialogueUI.ShowConversation(gateDialogue);

        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        // Hide friends using our existing fade transition.
        yield return cutsceneManager.EndWithFade();

        // Normal gameplay begins.
        currentStage = StoryStage.Exploring;

        Debug.Log("Story stage: " + currentStage);
    }

    public void TryStartFountainNoise()
    {
        if (currentStage != StoryStage.Exploring ||
            cutsceneManager.IsRunning ||
            !dialogueUI.CanInteract)
        {
            return;
        }

        if (beforeScareDialogue == null ||
            beforeScareDialogue.Length == 0)
        {
            Debug.LogError("Noise dialogue is not configured.");
            return;
        }

        if (!cutsceneManager.BeginCutscene(false))
        {
            return;
        }

        currentStage = StoryStage.HearingNoise;

        StartCoroutine(PlayFountainNoise());
    }

    private IEnumerator PlayFountainNoise()
    {
        // Play the mysterious rustling sound.
        if (audioController != null)
            audioController.PlayLeaves();
        
        cameraFollowShake.Shake(
            noiseShakeDuration,
            noiseShakeStrength
        );

        yield return new WaitForSeconds(noiseShakeDuration);

        yield return new WaitForSeconds(noisePostShakeDelay);

        dialogueUI.ShowConversation(beforeScareDialogue);

        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        currentStage = StoryStage.ApproachingFountain;

        cutsceneManager.EndCutscene();

        Debug.Log("Story stage: " + currentStage);
    }

    public void TryStartFountainScare()
    {
        if (currentStage != StoryStage.ApproachingFountain ||
            cutsceneManager.IsRunning ||
            !dialogueUI.CanInteract)
        {
            return;
        }

        if (cameraFollowShake == null ||
            afterScareDialogue == null ||
            afterScareDialogue.Length == 0)
        {
            Debug.LogError("Fountain scare is not configured.");
            return;
        }

        if (!cutsceneManager.BeginCutscene(false))
        {
            return;
        }

        currentStage = StoryStage.FountainScare;

        StartCoroutine(PlayFountainScare());
    }

    private IEnumerator PlayFountainScare()
    {
        // Play the rat squeak.
        if (audioController != null)
            audioController.PlayRat();
        
        // The rat suddenly jumps out.
        cameraFollowShake.Shake(
            shakeDuration,
            shakeStrength
        );

        // Wait for the camera shake to finish.
        yield return new WaitForSeconds(shakeDuration);

        // Brief suspense before the dialogue appears.
        yield return new WaitForSeconds(postShakeDelay);

        // The group reacts to the rat.
        dialogueUI.ShowConversation(afterScareDialogue);

        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        currentStage = StoryStage.SearchingNecklace;

        cutsceneManager.EndCutscene();

        Debug.Log("Story stage: " + currentStage);
    }

    public bool TryStartNecklaceCutscene()
    {
        if (currentStage != StoryStage.SearchingNecklace ||
            cutsceneManager.IsRunning ||
            !dialogueUI.CanInteract)
        {
            return false;
        }

        if (necklaceFormation == null ||
            necklaceDialogue == null ||
            necklaceDialogue.Length == 0)
        {
            Debug.LogError("Necklace cutscene is not configured.");
            return false;
        }

        if (!cutsceneManager.BeginCutscene(false))
        {
            return false;
        }

        currentStage = StoryStage.NecklaceCutscene;

        StartCoroutine(PlayNecklaceCutscene());

        return true;
    }

    private IEnumerator PlayNecklaceCutscene()
    {
        // Fade to black before repositioning characters.
        yield return screenFade.FadeTo(1f, 0.9f);

        // Apply the necklace cutscene formation.
        cutsceneManager.ApplyFormation(necklaceFormation);

        // Make all three friends appear.
        cutsceneManager.SetFriendsVisible(true);

        // Allow the camera to settle.
        yield return new WaitForSecondsRealtime(0.3f);

        // Reveal the group.
        yield return screenFade.FadeTo(0f, 0.9f);

        // Play the necklace discovery conversation.
        dialogueUI.ShowConversation(necklaceDialogue);

        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        // Hide the friends through our existing fade.
        yield return cutsceneManager.EndWithFade();

        // Unlock the main school entrance stage.
        currentStage = StoryStage.HeadingToEntrance;

        Debug.Log("Story stage: " + currentStage);
    }

    public void TryEnterSchool()
    {
        if (cutsceneManager.IsRunning ||
            !dialogueUI.CanInteract)
        {
            return;
        }

        // Prevent entering before the necklace discovery.
        if (currentStage != StoryStage.HeadingToEntrance)
        {
            if (currentStage == StoryStage.Exploring ||
                currentStage == StoryStage.ApproachingFountain ||
                currentStage == StoryStage.SearchingNecklace)
            {
                dialogueUI.ShowConversation(
                    entranceBlockedDialogue
                );
            }

            return;
        }

        // Check that the ending is configured.
        if (endingDialogue == null ||
            endingDialogue.Length == 0 ||
            endingText == null)
        {
            Debug.LogError("Ending sequence is not configured.");
            return;
        }

        if (!cutsceneManager.BeginCutscene(false))
        {
            return;
        }

        currentStage = StoryStage.Ending;

        StartCoroutine(PlayEnding());
    }

    private IEnumerator PlayEnding()
    {
        // Play the entrance sound and fade out the outdoor ambience.
        if (audioController != null)
        {
            audioController.PlayGate();
            audioController.FadeOutAmbience(
                endingFadeDuration
            );
        }
        
        // Represent entering the school building.
        yield return screenFade.FadeTo(
            1f,
            endingFadeDuration
        );

        // Brief pause before the conversation.
        yield return new WaitForSecondsRealtime(
            endingDialogueDelay
        );

        // Conversation inside the school.
        dialogueUI.ShowConversation(endingDialogue);

        yield return new WaitUntil(
            () => !dialogueUI.IsOpen
        );

        // Brief silence after the conversation.
        yield return new WaitForSecondsRealtime(
            endingTextDelay
        );

        // Display the ending text.
        endingText.SetActive(true);

        // Start the ending music.
        if (audioController != null)
            audioController.PlayEndingMusic();

        currentStage = StoryStage.Complete;

        Debug.Log("Story stage: " + currentStage);
    }
}