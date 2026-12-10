using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenu_behaviour : MonoBehaviour
{
    public void Playgame()
    {
        SceneManager.LoadScene("L1");
    }

    public void levelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }
}
