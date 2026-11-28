using UnityEngine;

public class NPCFacing : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite upSprite;

    public enum Direction
    {
        Down,
        Left,
        Right,
        Up
    }

    public void SetFacing(Direction direction)
    {
        switch (direction)
        {
            case Direction.Down:
                spriteRenderer.sprite = downSprite;
                break;

            case Direction.Left:
                spriteRenderer.sprite = leftSprite;
                break;

            case Direction.Right:
                spriteRenderer.sprite = rightSprite;
                break;

            case Direction.Up:
                spriteRenderer.sprite = upSprite;
                break;
        }
    }
}