using UnityEngine;

// Closes the parent window when the player interacts with this button
// then notifies LevelManager that an objective is complete
public class CloseButton : MonoBehaviour, IInteractable
{
    public void Interact()
    {

        transform.parent.gameObject.SetActive(false);

        LevelManager levelManager = FindFirstObjectByType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.CompleteObjective();
        }
    }
}