using UnityEngine;

// goes on a checkpoint
// to use this: creat an empty and move it to where clippy should respawn
// add the checkpoint script as well
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private ClippyPlayer clippy;
    [SerializeField] private float reachDistance = 1f;

    private bool reached = false;

    void Update()
    {
        if (reached) return;

        float distance = Vector2.Distance(clippy.transform.position, transform.position);

        // close enough
        if (distance < reachDistance)
        {
            clippy.ChangeSpawnPoint(transform);
            reached = true;
        }
    }
}
