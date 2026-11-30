using System;
using System.Collections;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private GameObject cutsceneCharacters;
    [SerializeField] private ScreenFade screenFade;
    [Header("Cutscene NPCs")]
    [SerializeField] private NPCFacing yuki;
    [SerializeField] private NPCFacing kantei;
    [SerializeField] private NPCFacing reisou;

    public bool IsRunning { get; private set; }

    private void Awake()
    {
        cutsceneCharacters.SetActive(false);
    }

    public bool BeginCutscene(bool showFriends)
    {
        if (IsRunning || dialogueUI.IsOpen)
        {
            return false;
        }

        IsRunning = true;

        playerMovement.SetCutsceneLocked(true);
        dialogueUI.SetInteractionLocked(true);

        cutsceneCharacters.SetActive(showFriends);

        return true;
    }
    
        public void ApplyFormation(CutsceneFormation formation)
    {
        if (!IsRunning ||
            formation == null ||
            yuki == null ||
            kantei == null ||
            reisou == null ||
            formation.miyatoPosition == null ||
            formation.yukiPosition == null ||
            formation.kanteiPosition == null ||
            formation.reisouPosition == null)
        {
            Debug.LogError("Cutscene formation is not configured.");
            return;
        }

        // Position and orient Miyato.
        playerMovement.SetCutscenePose(
            formation.miyatoPosition.position,
            formation.miyatoFacing
        );

        // Position and orient the three friends.
        PositionNPC(
            yuki,
            formation.yukiPosition,
            formation.yukiFacing
        );

        PositionNPC(
            kantei,
            formation.kanteiPosition,
            formation.kanteiFacing
        );

        PositionNPC(
            reisou,
            formation.reisouPosition,
            formation.reisouFacing
        );
    }

    private void PositionNPC(
        NPCFacing npc,
        Transform positionMarker,
        NPCFacing.Direction facing)
    {
        npc.transform.position = positionMarker.position;
        npc.SetFacing(facing);
    }

    public bool TryGetGroupLightCenter(out Vector3 center)
    {
        center = Vector3.zero;

        if (!IsRunning ||
            !cutsceneCharacters.activeInHierarchy ||
            yuki == null ||
            kantei == null ||
            reisou == null)
        {
            return false;
        }

        center = (
            playerMovement.transform.position +
            yuki.transform.position +
            kantei.transform.position +
            reisou.transform.position
        ) / 4f;

        return true;
    }
    public void SetFriendsVisible(bool visible)
    {
        if (IsRunning)
        {
            cutsceneCharacters.SetActive(visible);
        }
    }

    public void EndCutscene()
    {
        cutsceneCharacters.SetActive(false);

        IsRunning = false;

        playerMovement.SetCutsceneLocked(false);
        dialogueUI.SetInteractionLocked(false);
    }

    public bool PlayConversation(
        DialogueUI.DialogueLine[] lines,
        bool showFriends,
        Action completed = null)
    {
        if (lines == null || lines.Length == 0)
        {
            return false;
        }

        if (!BeginCutscene(showFriends))
        {
            return false;
        }

        dialogueUI.ShowConversation(lines, () =>
        {
            if (showFriends)
            {
                StartCoroutine(
                    EndWithFade(completed)
                );
            }
            else
            {
                EndCutscene();
                completed?.Invoke();
            }
        });

        return true;
    }

    public IEnumerator EndWithFade(Action completed = null)
    {
        // Gradually fade to black.
        yield return screenFade.FadeTo(1f, 0.9f);

        // Hide the friends while the screen is black.
        cutsceneCharacters.SetActive(false);

        // Briefly hold the black screen.
        yield return new WaitForSecondsRealtime(0.3f);

        // Gradually return to gameplay.
        yield return screenFade.FadeTo(0f, 0.9f);

        // Restore movement and interactions.
        EndCutscene();

        completed?.Invoke();
    }

    [ContextMenu("Test Cutscene")]
    private void TestCutscene()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        PlayConversation(new DialogueUI.DialogueLine[]
        {
            new DialogueUI.DialogueLine(
                "Yuki", "So, we're finally here."),

            new DialogueUI.DialogueLine(
                "Kantei", "Getting inside was easier than I thought."),

            new DialogueUI.DialogueLine(
                "Reisou", "It's pretty quiet, isn't it?"),

            new DialogueUI.DialogueLine(
                "Miyato", "Let's take a look around.")
        }, true);
    }
}