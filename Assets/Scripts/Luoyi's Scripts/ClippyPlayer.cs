using UnityEngine;
using UnityEngine.InputSystem;

// Interfaces
// Any object that wants to work with Clippy implements one of these.

// Things you press E to interact with, like pop-ups, buttons
public interface IInteractable
{
    void Interact();
}

// Things you can pick up and put down, like screen pieces
public interface IPickable
{
    void PickUp(Transform player);
    void PutDown();
    void ReturnToStart();
}

// AI disclosure: the wall jump system (wallJumpTimer, wallGraceTimer, lastTouchedWall,
// WallSide and the wall jump branch in Update) was rewritten with AI help at my
// teammate's request. Level of ownership: generated but reviewed and understood.
public class ClippyPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float interactRange = 1f;
    public float wallJumpPush = 6f;     // how hard a wall jump pushes Clippy sideways
    public float wallJumpTime = 0.2f;   // how long left/right keys are ignored after a wall jump
    public float wallGraceTime = 0.15f; // how long Clippy still "remembers" a wall after leaving it
    public float deathHeight = -10f;   // falling below this Y position kills Clippy
    public LayerMask groundLayer;
    public LayerMask wallLayer;         // walls Clippy can jump off

    Rigidbody2D rb;
    float wallJumpTimer;     // counts down after a wall jump
    float wallGraceTimer;    // counts down after leaving a wall
    int lastTouchedWall;     // side of the last wall touched: -1 = left, 1 = right
    IPickable heldItem;      // what Clippy is holding right now (null = nothing)
    Vector3 startPosition;   // where Clippy respawns after dying
    Transform checkpointSpawn; // where Clippy will respawn later

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Fell off the screen?
        if (transform.position.y < deathHeight)
        {
            Die();
        }
        wallJumpTimer -= Time.deltaTime;

        // Remember the last wall Clippy touched, for a short time after leaving it
        int wall = WallSide();
        if (wall != 0)
        {
            lastTouchedWall = wall;
            wallGraceTimer = wallGraceTime;
        }
        else
        {
            wallGraceTimer -= Time.deltaTime;
        }

        // Move left / right
        // (skipped for a moment after a wall jump, so the sideways push isn't cancelled)
        float x = 0f;
        if (kb.aKey.isPressed) x = -1f;
        if (kb.dKey.isPressed) x = 1f;

        if (wallJumpTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);
        }


        // Two types of jump
        // Normal jump: on the ground 
        // Wall jump: hold the direction pointing away from the wall + in the air
        if (kb.spaceKey.wasPressedThisFrame)
        {
            if (IsOnGround())
            {
                // Normal jump: straight up
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            //press the direction key that is away from the direction of wall
            else if (wallGraceTimer > 0f && x == -lastTouchedWall)
            {
                // Wall jump: up, and away from the wall
                rb.linearVelocity = new Vector2(-lastTouchedWall * wallJumpPush, jumpForce);
                wallJumpTimer = wallJumpTime;
                wallGraceTimer = 0f; // one wall touch = one wall jump
            }
        }

        // Press E
        if (kb.eKey.wasPressedThisFrame)
        {
            PressE();
        }
    }

    // I use BoxCast instead of Raycast because during testing Clippy sometimes couldn't jump.
    // A Raycast can't detect the ground when Clippy is only partly standing on it.
    bool IsOnGround()
    {
        Bounds b = GetComponent<Collider2D>().bounds;
        Vector2 feet = new Vector2(b.center.x, b.min.y);         // bottom middle of Clippy
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);       // almost as wide as Clippy
        return Physics2D.BoxCast(feet, size, 0f, Vector2.down, 0.05f, groundLayer);
    }

    // Checks for a wall on either side. Returns -1 = left, 1 = right, 0 = none
    int WallSide()
    {
        float distance = GetComponent<Collider2D>().bounds.extents.x + 0.1f;
        if (Physics2D.Raycast(transform.position, Vector2.left, distance, wallLayer)) return -1;
        if (Physics2D.Raycast(transform.position, Vector2.right, distance, wallLayer)) return 1;
        return 0;
    }

    // Called by glitches and traps. Sends Clippy back to the start.
    public void Die()
    {
        Debug.Log("Clippy died");

        if (heldItem != null)
        {
            heldItem.ReturnToStart();
            heldItem = null;
        }

        // condition for if there are checkpoints 
        if (checkpointSpawn != null)
        {
            transform.position = checkpointSpawn.position;
        }
        else
        {
            transform.position = startPosition;
        }

        rb.linearVelocity = Vector2.zero;   // stop all movement
    }

    void PressE()
    {
        // if holding something， put it down.
        if (heldItem != null)
        {
            heldItem.PutDown();
            heldItem = null;
            return;
        }

        // Otherwise look at everything inside a circle around Clippy.
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, interactRange);
        foreach (Collider2D thing in nearby)
        {
            IPickable pickable = thing.GetComponent<IPickable>();
            if (pickable != null)
            {
                pickable.PickUp(transform);
                heldItem = pickable;
                return;
            }

            IInteractable interactable = thing.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact();
                return;
            }
        }
    }

    public void SetCheckpoint(Transform spawn)
    {
        checkpointSpawn = spawn;
    }
}