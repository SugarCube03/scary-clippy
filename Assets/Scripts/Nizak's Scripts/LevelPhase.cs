using UnityEngine;
using System.Collections;

public abstract class LevelPhase : MonoBehaviour
{
    // Every phase must say what it does and when it's finished
    public abstract IEnumerator RunSection();
    [SerializeField] private Transform contentParent; //transfrom use dso we can get its children, game object cant

    public void HideAll()
    {
        if (contentParent == null) return;

        foreach (Transform child in contentParent)
        {
            Hide(child.gameObject);
        }
    }

    // Helpers
    protected void Reveal(params GameObject[] objs)
    {
        foreach (GameObject o in objs) o.SetActive(true);
    }

    protected void Hide(params GameObject[] objs)
    {
        foreach (GameObject o in objs) o.SetActive(false);
    }

    // "Wait until something is dropped in this trash"
    protected IEnumerator WaitForDrop(DropZone zone)
    {
        zone.ResetAccepted();
        yield return new WaitUntil(() => zone.HasBeenAccepted());
    }
}