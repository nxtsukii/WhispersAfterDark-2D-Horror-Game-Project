using UnityEngine;

public class FountainScareTrigger : MonoBehaviour
{
    public enum TriggerType
    {
        Noise,
        Rat
    }

    [SerializeField] private StoryController storyController;
    [SerializeField] private TriggerType triggerType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryTrigger(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryTrigger(other);
    }

    private void TryTrigger(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (triggerType == TriggerType.Noise)
        {
            storyController.TryStartFountainNoise();
        }
        else if (triggerType == TriggerType.Rat)
        {
            storyController.TryStartFountainScare();
        }
    }
}