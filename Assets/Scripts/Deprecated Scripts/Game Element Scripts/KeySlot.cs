using UnityEngine;

// Put the right item here to open a door
public class KeySlot : MonoBehaviour
{
    public string requiredItemId = "key";   // required an item to trigger
    public GameObject[] doors;                 // the door to open

    bool isFilled;   // if already has the right item in it

    public void TryAccept(ScreenPiece item)
    {
        if (isFilled) return;                        // already done
        if (item.itemId != requiredItemId) return;   // wrong item

        isFilled = true;
        item.transform.position = transform.position;      // put the item into the slot
        item.GetComponent<Collider2D>().enabled = false;// so Clippy can't pick it up again
        foreach (GameObject door in doors)
        {
            door.SetActive(!door.activeSelf);  // make the door disappear
        }
        LevelManager levelManager = FindFirstObjectByType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.CompleteObjective();
        }
    }
}