
using UnityEngine;
using System.Collections;
public class FileOnePhase : LevelPhase
{
    [Header("Scene objects")]
    [SerializeField] private GameObject fileOne;
    [SerializeField] private DropZone trash;

    public override IEnumerator RunPhase()
    {
        Reveal(fileOne);
        yield return WaitForDrop(trash);
    }
}