using UnityEngine;
using System.Collections;

/// <summary>
/// Phase 2: a glitch brings a second file. The player carries it toward the trash,
/// crossing a trigger zone that moves the trash and reveals new platforms.
/// Ends when the trash accepts the second file in its new spot.
/// </summary>
public class FileTwoPhase : LevelPhase
{
    [Header("Scene objects")]
    [SerializeField] private GameObject file2;
    [SerializeField] private DropZone trash;
    [SerializeField] private GameObject platforms;

    [SerializeField] private GameObject ScrollWall;
    [SerializeField] private GameObject MenuWall;
    

    [Header("The crossing")]
    [Tooltip("Invisible zone the player must cross while carrying file 2.")]
    [SerializeField] private OneShotTrigger crossing;
    [Tooltip("Empty object marking where the trash moves to.")]
    [SerializeField] private Transform trashSpotB;

    public override IEnumerator RunPhase()
    {
        Reveal(file2, crossing.gameObject);
        Reveal(ScrollWall);

        yield return new WaitUntil(() => crossing.isUsed());


        Hide(crossing.gameObject);
        Reveal(platforms);
        Reveal(MenuWall);
        
        trash.transform.position = trashSpotB.position;   

        yield return WaitForDrop(trash);
        
    }
}