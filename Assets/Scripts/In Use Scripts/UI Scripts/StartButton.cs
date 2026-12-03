using Unity.VisualScripting;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;

    public void clicked()
    {
        startPanel.SetActive(false);
    }
}
