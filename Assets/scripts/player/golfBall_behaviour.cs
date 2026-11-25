using UnityEngine;

public class golfBall_behaviour : MonoBehaviour
{

    private Rigidbody2D rb;

    //vectors and transform for ball aiming
    private Vector2 initAim, finalAim, realAim;
    //mouse positon
    private Vector3 mousePos;
    //multiplier for the force added to the ball
    public float forceMult;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();        
    }

    private void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            transform.localEulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0.0f) ;
            mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
            finalAim = new Vector2(mousePos.x, mousePos.y);
            realAim = (initAim - finalAim);
            Debug.Log(finalAim);
            Debug.Log(realAim);
            rb.AddForce(realAim * forceMult);
        }
    }

    private void OnMouseDown()
    {
        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
        initAim = new Vector2(mousePos.x, mousePos.y);
        Debug.Log(initAim);
    }
}
