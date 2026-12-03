using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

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
    [SerializeField] private OneShotTrigger crossing;
    [SerializeField] private Transform trashSpotB;

    [Header("Respawn")]
    [SerializeField] private ClippyPlayer clippy;
    [SerializeField] private Transform spawnSpotB;

    public override IEnumerator RunSection()
    {
        Reveal(file2, crossing.gameObject, ScrollWall);

        yield return new WaitUntil(() => crossing.isUsed());


        Hide(crossing.gameObject);
        Reveal(platforms, MenuWall);

        trash.transform.position = trashSpotB.position;
        clippy.ChangeSpawnPoint(spawnSpotB);

        yield return WaitForDrop(trash);

    }
}