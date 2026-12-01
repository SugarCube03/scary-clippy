using UnityEngine;
using System.Collections;

/// <summary>
/// Phase 2: a glitch brings a second file. The player carries it toward the trash,
/// crossing a trigger zone that moves the trash and reveals new platforms.
/// Ends when the trash accepts the second file in its new spot.
/// </summary>
public class Finalphase : LevelPhase
{
    [Header("Scene objects")]
    [SerializeField] private GameObject file2;
    [SerializeField] private DropZone target;
    [SerializeField] private GameObject platforms;
    [SerializeField] private GameObject MenuWall;
    [SerializeField] private GameObject glitches;
    

    [Header("The crossing")]
    [Tooltip("Invisible zone the player must cross while carrying file 2.")]
    [SerializeField] private OneShotTrigger crossing;
    [Tooltip("Empty object marking where the trash moves to.")]
    [SerializeField] private Transform trashSpotB;

    public override IEnumerator RunPhase()
    {
        

        Reveal(platforms);
        Reveal(MenuWall);
        yield return new WaitUntil(() => crossing.isUsed());
        
        
    }
}