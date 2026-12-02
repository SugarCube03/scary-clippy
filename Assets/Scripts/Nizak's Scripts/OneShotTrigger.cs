using UnityEngine;
using UnityEngine.Events;

// Fires once, when the player walks back into the zone while carrying the right item.
// It only arms after the player has left the zone at least once.
// Needs: Collider2D with "Is Trigger" ticked
public class OneShotTrigger : MonoBehaviour
{
    [SerializeField] private bool requireItem;
    [SerializeField] private string requiredItemId = "file";   // leave empty to accept any carried item
    [SerializeField] private UnityEvent onEnter;


    bool used;


    // Runs every time this object is switched on, so the phase system can re-enable it
    void OnEnable()
    {
        used = false;
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return; //already triggered
        if (!IsPlayerBody(other)) return; //the thing touching teh collider is not the player

        if (requireItem)
        {
            ClippyPlayer player = other.GetComponentInParent<ClippyPlayer>();
            ScreenPiece carried = player.GetComponentInChildren<ScreenPiece>(); // since the carried item become s achild of teh player
            if (carried == null) return;                                           // not carrying anything
            if (requiredItemId != "" && carried.itemId != requiredItemId) return;  // wrong item
        }

        used = true;
    }

    // checks it is teh collider of jsut teh player not teh item
    bool IsPlayerBody(Collider2D other)
    {
        if (other.GetComponent<ScreenPiece>() != null) return false;
        return other.GetComponentInParent<ClippyPlayer>() != null;
    }

    public bool isUsed()
    {
        return used;
    }
}