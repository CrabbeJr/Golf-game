using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class levelSelect_behaviour : MonoBehaviour
{

    private int numLevels = 8;

    public void back()
    {
        SceneManager.LoadScene("MainMenu");
    }


    public void selectLevel()
    {
        //function for selecting level

        string buttonName = EventSystem.current.currentSelectedGameObject.name;
        string levelName ="L" + buttonName[buttonName.Length - 1];

        //I tried to do some sort of verification for the level select, but it was wierd.
        SceneManager.LoadScene(levelName);
    }
}
