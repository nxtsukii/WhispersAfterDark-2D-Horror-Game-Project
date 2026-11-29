using UnityEngine;

public class CutsceneFormation : MonoBehaviour
{
    [Header("Character Positions")]
    public Transform miyatoPosition;
    public Transform yukiPosition;
    public Transform kanteiPosition;
    public Transform reisouPosition;

    [Header("Facing Directions")]
    public NPCFacing.Direction miyatoFacing =
        NPCFacing.Direction.Right;

    public NPCFacing.Direction yukiFacing =
        NPCFacing.Direction.Down;

    public NPCFacing.Direction kanteiFacing =
        NPCFacing.Direction.Left;

    public NPCFacing.Direction reisouFacing =
        NPCFacing.Direction.Up;
}