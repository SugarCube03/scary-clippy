using UnityEngine;

// Touching this kills Clippy
public class Glitch : MonoBehaviour
{
  void OnTriggerEnter2D(Collider2D other)
{
    ClippyPlayer player = other.GetComponent<ClippyPlayer>();
    if (player != null)
    {
        player.Die();
    }
}
}