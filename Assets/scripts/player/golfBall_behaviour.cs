using UnityEngine;

public class golfBall_behaviour : MonoBehaviour
{

    private Rigidbody2D rb;

    //enum for state machine
    enum State
    {
        MOVING,   //ball is moving through
        GREEN,    //ball is still on green
        STICKY,   //ball is on a sticky surface
        DEFAULT   //bal is still on something that isn't already mentioned

    }

    State currentState = State.MOVING;

    //following variables for movement
    private Vector2 initAim, finalAim, realAim;
    private Vector3 mousePos;
    public float forceMult;

    //variables for the position of the ball upon hitting a sticky surface.
    private Vector2 prevPos = Vector2.zero;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();        
    }

    private void Update()
    {
        //state for when ball is moving, the handling for the GREEN & DEFAULT cases are in serperate function
        switch (currentState)
        {
            case State.DEFAULT:

                if (Input.GetMouseButtonDown(0)) {
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    initAim = new Vector2(mousePos.x, mousePos.y);
                }

                else if (Input.GetMouseButtonUp(0)) {
                    transform.localEulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0.0f);
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    finalAim = new Vector2(mousePos.x, mousePos.y);
                    realAim = (initAim - finalAim);
                    rb.AddForce(realAim * forceMult);
                    currentState = State.MOVING;
                }
            break;

            case State.STICKY:

                transform.position = prevPos;
                rb.linearVelocity = Vector2.zero;

                if (Input.GetMouseButtonDown(0))
                {
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    initAim = new Vector2(mousePos.x, mousePos.y);
                }

                else if (Input.GetMouseButtonUp(0))
                {
                    transform.localEulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0.0f);
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    finalAim = new Vector2(mousePos.x, mousePos.y);
                    realAim = (initAim - finalAim);
                    rb.AddForce(realAim * forceMult);
                    currentState = State.MOVING;
                }
            break;

            case State.GREEN:

                if (Input.GetMouseButtonDown(0))
                {
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    initAim = new Vector2(mousePos.x, mousePos.y);
                }

                else if (Input.GetMouseButtonUp(0))
                {
                    transform.localEulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 0.0f);
                    mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    finalAim = new Vector2(mousePos.x, mousePos.y);
                    realAim = (initAim - finalAim);
                    rb.AddForce(new Vector2(realAim.x * forceMult,0));
                    currentState = State.MOVING;
                }
             break;


        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PhysicsMaterial2D mat = collision.collider.sharedMaterial;

        if (mat.name == "Sticky")
        {
            prevPos = transform.position;
            currentState = State.STICKY;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PhysicsMaterial2D mat = collision.collider.sharedMaterial;

        if (rb.linearVelocity == Vector2.zero)
        {
           if (mat.name != "Green")
            {
                currentState = State.DEFAULT;
            }

           else
            {
                currentState = State.GREEN;
            }

        }
    }

}
