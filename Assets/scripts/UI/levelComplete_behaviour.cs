
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelComplete_behaviour : MonoBehaviour
{

    public static bool levelComplete = false;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void nextLevel()
    {
        int nextLevelNum = (int)(SceneManager.GetActiveScene().name[1]) + 1;
        if (nextLevelNum < 9) {
            string nextLevel = "L" + (char)nextLevelNum;
            SceneManager.LoadScene(nextLevel);
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void mainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void exitGame()
    {
        Application.Quit();
        Debug.Log("Game is Exiting");
    }
}
