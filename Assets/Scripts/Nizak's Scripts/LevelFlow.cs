using UnityEngine;
using UnityEngine.Events;
using System.Collections;


public class LevelFlow : MonoBehaviour
{
    [Header("phases in Order")]
    [SerializeField] private LevelPhase[] phases;

    [Header("Testing")]
    [SerializeField] private int startAtPhase = 0;

    [Header("Events")]
    [SerializeField] private UnityEvent onLevelComplete;

    void Start()
    {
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
            yield return phases[i].RunPhase();   // wait here until this phase finishes
        }

        Debug.Log("Level complete");
        onLevelComplete.Invoke();
    }
}