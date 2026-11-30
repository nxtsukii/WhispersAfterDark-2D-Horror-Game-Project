
using UnityEngine;

public class SchoolEntranceInteraction : MonoBehaviour
{
    [SerializeField] private StoryController storyController;

    private bool playerInRange;

    private void Update()
    {
        if (playerInRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            storyController.TryEnterSchool();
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