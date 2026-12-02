using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip backgroundSound;
    private AudioSource audioSource;

    void Start()
    {
        PlayBackgroundSound();
    }

    public void PlayBackgroundSound()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = backgroundSound;
        audioSource.loop = true;
        audioSource.Play();
    }
}
