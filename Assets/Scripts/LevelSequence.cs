using UnityEngine;

public class LevelSequence : MonoBehaviour
{
    [SerializeField] int startPhase = -1;   // change while testing to skip ahead
    int current = -1;

    void Start() { GoToPhase(startPhase); }

    public void Advance() { GoToPhase(current + 1); }

    void GoToPhase(int index)
    {
        if (index >= transform.childCount) return;
        current = index;
        Debug.Log("Phase " + current);

        // Phases stack: this phase and every earlier one are on
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(i <= current);

        // Tell the new phase it has started
       // PhaseEvents events = transform.GetChild(current).GetComponent<PhaseEvents>();
        //if (events != null) events.onEnter.Invoke();
    }
}
