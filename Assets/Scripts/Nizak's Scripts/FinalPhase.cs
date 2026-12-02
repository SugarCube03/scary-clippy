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
    [SerializeField] private GameObject platforms;
    [SerializeField] private GameObject MenuWall;
    [SerializeField] private GameObject glitches;
     [SerializeField] private OneShotTrigger finalTarget;
    

    public override IEnumerator RunPhase()
    {
        Reveal(platforms,MenuWall,glitches,finalTarget.gameObject);
        yield return new WaitUntil(()=>finalTarget.isUsed());
        
    }
}