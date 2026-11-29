using UnityEngine;

public class NecklaceInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StoryController storyController;
    [SerializeField] private SpriteRenderer shineVisual;

    [Header("Shine Settings")]
    [SerializeField] private float pulseSpeed = 1.5f;

    private bool playerInRange;
    private Vector3 originalScale;
    private Color originalColor;

    private void Awake()
    {
        originalScale = shineVisual.transform.localScale;
        originalColor = shineVisual.color;

        shineVisual.enabled = false;
    }

    private void Update()
    {
        bool available =
            storyController.CurrentStage ==
            StoryController.StoryStage.SearchingNecklace;

        shineVisual.enabled = available;

        if (!available)
        {
            return;
        }

        AnimateShine();

        if (playerInRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            if (storyController.TryStartNecklaceCutscene())
            {
                shineVisual.enabled = false;
            }
        }
    }

    private void AnimateShine()
    {
        float pulse = (
            Mathf.Sin(Time.time * pulseSpeed * Mathf.PI * 2f)
            + 1f
        ) / 2f;

        float scale = Mathf.Lerp(0.8f, 1.3f, pulse);

        shineVisual.transform.localScale =
            originalScale * scale;

        Color color = originalColor;

        color.a = originalColor.a *
            Mathf.Lerp(0.4f, 1f, pulse);

        shineVisual.color = color;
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