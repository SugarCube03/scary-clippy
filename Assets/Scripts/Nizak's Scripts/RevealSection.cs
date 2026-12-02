using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class RevealSection : LevelPhase
{
    [Header("What this section shows")]
    [SerializeField] private GameObject[] toReveal;

    [Header("What ends this section")]
    [SerializeField] private DropZone endsWhenAccepted;

    [Header("Effects")]
    [SerializeField] private UnityEvent onRevealed;

    public override IEnumerator RunSection()
    {
        Reveal(toReveal);
        onRevealed.Invoke();

        if (endsWhenAccepted != null)
        {
            yield return WaitForDrop(endsWhenAccepted);
        }
    }
}