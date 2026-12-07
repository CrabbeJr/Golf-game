using UnityEngine;

public class golfBall_behaviour : MonoBehaviour
{

    private Rigidbody2D rb;

    //enum for state machine
    enum State
    {
        MOVING,   //ball is moving through
        GREEN,    //ball is still on green
        NOT_GREEN //bal is still on something that isn't the green
    }

    State currentState = State.MOVING;

    //following variables for movement
    private Vector2 initAim, finalAim, realAim;
    private Vector3 mousePos;
    public float forceMult;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();        
    }

    private void Update()
    {
        //state for when ball is moving, the handling for the GREEN & NOT_GREEN cases are in serperate function
        switch (currentState)
        {
            case State.NOT_GREEN:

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

        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PhysicsMaterial2D mat = collision.collider.sharedMaterial;

        if (rb.linearVelocity == Vector2.zero)
        {
           if (mat.name != "Green")
            {
                currentState = State.NOT_GREEN;
            }
           else
            {
                currentState = State.GREEN;
            }

        }
    }

}
