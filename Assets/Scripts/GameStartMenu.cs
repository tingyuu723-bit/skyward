using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartMenu : MonoBehaviour
{
    private static bool hasStarted = false;

    public GameObject gameCanvas;

    void Start()
    {
        if (hasStarted)
        {
            gameCanvas.SetActive(false);
        }
        else
        {
            gameCanvas.SetActive(true);
        }
    }

    public void StartGame()
    {
        hasStarted = true;
        SceneManager.LoadScene("CharacterSelect");
    }
}