using UnityEngine;
using UnityEngine.Events;

// A drop-off spot that needs no door.
// Needs: Collider2D with "Is Trigger" ticked
public class DropZone : MonoBehaviour
{
    [SerializeField] private string acceptedItemId = "file";   // empty = accept anything
    [SerializeField] private bool hideItemOnAccept = true;
    [SerializeField] private UnityEvent onAccepted;

    private bool hasAccepted;

    private Collider2D zone;

    void Awake()
    {
        zone = GetComponent<Collider2D>();
    }

    void Update()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(zone.bounds.center, zone.bounds.size, 0f);

        foreach (Collider2D hit in hits)
        {
            ScreenPiece piece = hit.GetComponent<ScreenPiece>();
            if (piece == null) continue;
            if (!CanAccept(piece)) continue;

            Accept(piece);
            return;
        }
    }

    public void ResetAccepted()
    {
        hasAccepted = false;
    }

    private bool CanAccept(ScreenPiece piece)
    {
        bool beingCarried = piece.GetComponentInParent<ClippyPlayer>() != null;
        if (beingCarried) return false;

        bool anyItemAllowed = string.IsNullOrEmpty(acceptedItemId);
        return anyItemAllowed || piece.itemId == acceptedItemId;
    }

    private void Accept(ScreenPiece piece)
    {
        piece.GetComponent<Collider2D>().enabled = false;

        if (hideItemOnAccept)
        {
            piece.gameObject.SetActive(false);
        }

        hasAccepted = true;
        onAccepted.Invoke();
    }

    public bool HasBeenAccepted()
    {
    return hasAccepted;
    }

    public void MoveDropZone(Transform newSpot)
    {
        transform.position = newSpot.position;
    }

}