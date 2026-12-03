using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private string firstLevelName = "LevelTutorial";

    public void StartGame()
    {
        SceneManager.LoadScene(firstLevelName);
    }
}