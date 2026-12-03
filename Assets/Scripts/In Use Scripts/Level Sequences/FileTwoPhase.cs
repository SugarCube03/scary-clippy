using UnityEngine;
using System.Collections;
//in the totrial ther was a special phase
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



    public override IEnumerator RunSection()
    {
        Reveal(file2, crossing.gameObject, ScrollWall);

        yield return new WaitUntil(() => crossing.isUsed());


        Hide(crossing.gameObject);
        Reveal(platforms, MenuWall);

        trash.transform.position = trashSpotB.position;

        yield return WaitForDrop(trash);

    }
}