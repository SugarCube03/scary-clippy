using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private AudioClip backgroundSound;
    private AudioSource audioSource;
    [SerializeField] private int totalObjectives;
    [SerializeField] private int completedObjectives = 0;

    void Start()
    {
        PlayBackgroundSound();
    }

    // checks if all necessary objectives are done
    public bool AreObjectivesComplete()
    {
        return totalObjectives == completedObjectives;
    }

    // completed a new objective
    public void CompleteObjective()
    {
        // guard against overincrementing
        if (completedObjectives < totalObjectives)
        {
            completedObjectives++;
        }
    }

    public void PlayBackgroundSound()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = backgroundSound;
        audioSource.loop = true;
        audioSource.Play();
    }

}


