using UnityEngine;

public class hole_behaviour : MonoBehaviour
{

    //getting level complete object
    [SerializeField] private GameObject levelComplete;

    private void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log(col.gameObject.name + " entered trigger");

        if (col.gameObject.name == "golfBall")
        {
            Debug.Log("ball collided");
            Instantiate(levelComplete, Vector3.zero, Quaternion.identity);
        }
    }
}
