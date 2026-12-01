using UnityEngine;
using UnityEngine.Events;

// A drop-off spot that needs no door. Needs: Collider2D with "Is Trigger" ticked
public class DropZone : MonoBehaviour
{
    [SerializeField] private string acceptedItemId = "file";   // leave empty to accept anything
    [SerializeField] private bool hideItemOnAccept = true;
    [SerializeField] private UnityEvent onAccepted;

    Collider2D col;

    void Awake() { col = GetComponent<Collider2D>(); }

    void Update()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(col.bounds.center, col.bounds.size, 0f);
        foreach (Collider2D hit in hits)
        {
            ScreenPiece piece = hit.GetComponent<ScreenPiece>();
            if (piece == null)
            {
                continue;
            } 
            if (piece.GetComponentInParent<ClippyPlayer>() != null)
            {
                continue;   // still being carried
            }

            if (acceptedItemId != "" && piece.itemId != acceptedItemId)
            {
                continue;
            } 

            hit.enabled = false;

            if (hideItemOnAccept) piece.gameObject.SetActive(false);
            onAccepted.Invoke();
            return;
        }
    }
}