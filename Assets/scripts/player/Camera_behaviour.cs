using UnityEngine;

public class Camera_behaviour : MonoBehaviour
{
    //looked at https://www.youtube.com/watch?v=HxnpWhxjJwE to figure out camera zoom.

    //variables from video
    private float zoom;
    private float zoomMult = 1f;
    private float minZoom = 4f;
    private float maxZoom = 6f;
    private float velocity = 0f;
    private float smoothTime = 0.5f;

    [SerializeField] private Camera cam;

    Transform playerPos;
    Rigidbody2D playerRb;

    private void Start()
    {
        //setting camera zoom to the one set initialy in camera
        zoom = cam.orthographicSize;

        playerPos = GameObject.FindGameObjectWithTag("Player").transform;
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        zoom = Mathf.Abs(playerRb.linearVelocity.x) * zoomMult;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, zoom, ref velocity, smoothTime);
                                                     //added 1 to y just to offset the camera a little
        cam.transform.position = new Vector3 (playerPos.position.x, playerPos.position.y + 1, -10);
    }
}
