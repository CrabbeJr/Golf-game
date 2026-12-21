using UnityEngine;

public class hole_behaviour : MonoBehaviour
{

    //getting level complete object
    [SerializeField] private GameObject levelComplete;

    private void OnTriggerEnter2D(Collider2D col)
    {

        if (col.gameObject.name == "golfBall")
        {
            levelComplete.SetActive(true);
            levelComplete_behaviour.levelComplete = true;
        }
    }
}
