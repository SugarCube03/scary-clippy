using UnityEngine;

public class SimpleGlitch : MonoBehaviour
{
    public float minWait = 0.5f;      // shortest calm time between bursts
    public float maxWait = 3f;        // longest calm time between bursts
    public float burstTime = 0.3f;    // how long a burst lasts
    public float maxOffset = 0.15f;   // max red/cyan separation during a burst
    public float idleOffset = 0.01f;  // tiny separation when calm
    public float jerkAmount = 0.2f;   // how far the sprite jumps sideways in a burst
 
    SpriteRenderer main, red, cyan;
    float nextBurst, burstEnd, lastJerk;
 
    void Start()
    {
        main = GetComponent<SpriteRenderer>();
        red = MakeGhost("RedGhost", Color.red);
        cyan = MakeGhost("CyanGhost", Color.cyan);
        nextBurst = Time.time + Random.Range(minWait, maxWait);
    }
 
    // Creates a child object that draws the same sprite, tinted and see-through
    SpriteRenderer MakeGhost(string ghostName, Color tint)
    {
        GameObject g = new GameObject(ghostName);
        g.transform.SetParent(transform, false);
        SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
        sr.sprite = main.sprite;
        sr.color = new Color(tint.r, tint.g, tint.b, 0.6f);
        sr.sortingLayerID = main.sortingLayerID;
        sr.sortingOrder = main.sortingOrder - 1; // draw behind the real sprite
        return sr;
    }
 
    void Update()
    {
        // Is it time to start a new burst?
        if (Time.time >= nextBurst)
        {
            burstEnd = Time.time + burstTime;
            nextBurst = burstEnd + Random.Range(minWait, maxWait);
        }
        bool bursting = Time.time < burstEnd;
 
        // Keep the ghosts matching the main sprite (handles animations / flipping)
        red.sprite = main.sprite;
        cyan.sprite = main.sprite;
        red.flipX = cyan.flipX = main.flipX;
 
        // Aberration: push red right and cyan left. Bigger and random during a burst.
        float offset = bursting ? Random.Range(0.3f, 1f) * maxOffset : idleOffset;
        red.transform.localPosition = new Vector3(offset, 0, 0);
        cyan.transform.localPosition = new Vector3(-offset, 0, 0);
 
        // Glitch: jump the whole sprite sideways by a new random amount each frame of the burst
        float jerk = bursting ? Random.Range(-jerkAmount, jerkAmount) : 0f;
        transform.position += new Vector3(jerk - lastJerk, 0, 0);
        lastJerk = jerk;
    }
}