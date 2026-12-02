using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    void OnTriggerEnter2D(Collider2D other)
    {
        ClippyPlayer player = other.GetComponent<ClippyPlayer>();

        if (player != null)
        {
            player.SetCheckpoint(spawnPoint);
        }
    }
}