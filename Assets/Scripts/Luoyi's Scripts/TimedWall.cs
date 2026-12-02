using UnityEngine;

// A wall that keeps appearing and disappearing.
public class TimedWall : MonoBehaviour
{
    public float showTime = 2f;   // seconds the wall stays visible
    public float hideTime = 2f;   // seconds the wall stays hidden

    float timer;
    bool isShown = true;

    void Start()
    {
        timer = showTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            isShown = !isShown;

            foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>()) r.enabled = isShown;
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>()) c.enabled = isShown;

            timer = isShown ? showTime : hideTime;     // restart the countdown
        }
    }
}