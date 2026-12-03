using UnityEngine;
using System.Collections;


//goes throgh the phases of the level and reveals the portal when all phases take place
public class LevelFlow : MonoBehaviour
{
    [Header("phases in Order")]
    [SerializeField] private LevelPhase[] phases;

    [Header("Testing")]
    [SerializeField] private int startAtPhase = 0;

    
    [SerializeField] private Portal levelPortal;

    GameObject portalObject;
    void Start()
    {
        portalObject = levelPortal.gameObject;
        portalObject.SetActive(false);
        for(int i = 1; i<phases.Length; i++)
        {
            phases[i].HideAll();
        }
        StartCoroutine(RunSequence());
    }

    private IEnumerator RunSequence()
    {
        for (int i = startAtPhase; i < phases.Length; i++)
        {
            Debug.Log("Phase " + i + " started: " + phases[i].name);
            yield return phases[i].RunSection();   // wait here until this phase finishes
        }

        Debug.Log("Level complete");
        GameObject portalObject = levelPortal.gameObject;
        portalObject.SetActive(true);
    }
}