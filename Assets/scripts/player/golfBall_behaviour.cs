
using UnityEngine;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine.UIElements;


public class golfBall_behaviour : MonoBehaviour
{

    private Rigidbody2D rb;

    //enum for state machine
    private enum State
    {
        MOVING,   //ball is moving through
        GREEN,    //ball is still on green
        STICKY,   //ball is on a sticky surface
        DEFAULT   //bal is still on something that isn't already mentioned
    }

    private State currentState = State.MOVING;


    //following variables for movement
    private Vector2 initAim, finalAim, realAim;
    private Vector3 mousePos;
    public float forceMult;
    bool initAimGot = false;

    //variables for the position of the ball upon hitting a sticky surface.
    private Vector2 prevPos = Vector2.zero;


    //instantiating variable for ball trajectory - got from https://www.youtube.com/watch?v=2mim059mqgw&t=196s
    private float timeStep = 0.02f;
    private int maxCalculationSteps = 45;
    [Range(0.01f, 1.0f)]
    private float tolerance;

    LineRenderer lineRenderer;

   RaycastHit hit;
   readonly List<Vector3> points = new(); 
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();     
        lineRenderer = GetComponent<LineRenderer>();   
    }

    private void shootBall(ref State currentState)
    {
        if (currentState == State.DEFAULT || currentState == State.STICKY) {

            if (currentState == State.STICKY)
            {
                transform.position = prevPos;
                rb.linearVelocity = Vector2.zero;
            }

            if (Input.GetMouseButtonDown(0) && !(initAimGot)) 
                    {
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        initAim = new Vector2(mousePos.x, mousePos.y);
                        initAimGot = true;
                    }

                    else if (Input.GetMouseButton(0))
                    {
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        finalAim = new Vector2(mousePos.x, mousePos.y);
                        realAim = (initAim - finalAim);
                        realAim = new Vector2(Mathf.Clamp(realAim.x, -1.2f, 1.2f), Mathf.Clamp(realAim.y, -0.6f, 1.6f));
                        showTrajectory(realAim*forceMult);
                    }

                    else if (Input.GetMouseButtonUp(0))
                    {
                        lineRenderer.positionCount = 0;
                        initAimGot = false;
                        rb.linearVelocity = (realAim * forceMult);
                        currentState = State.MOVING;
                    }
            }

            else 
            {
               if (Input.GetMouseButtonDown(0) && !(initAimGot)) 
                    {
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        initAim = new Vector2(mousePos.x, mousePos.y);
                        initAimGot = true;
                    }

                    else if (Input.GetMouseButton(0))
                    {
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        finalAim = new Vector2(mousePos.x, mousePos.y);
                        realAim = (initAim - finalAim);
                        realAim = new Vector2(Mathf.Clamp(realAim.x, -1.2f, 1.2f), 0);
                        showTrajectory(realAim*forceMult);
                    }

                    else if (Input.GetMouseButtonUp(0))
                    {
                        lineRenderer.positionCount = 0;
                        initAimGot = false;
                        rb.linearVelocity = (realAim * forceMult);
                        currentState = State.MOVING;
                    }
            }
    }

    private void Update()
    {
        //state for when ball is moving, the handling for the GREEN & DEFAULT cases are in serperate function
        switch (currentState)
        {
            case State.DEFAULT:

                shootBall(ref currentState);
            break;

            case State.STICKY:

                shootBall(ref currentState);
            break;

            case State.GREEN:

                shootBall(ref currentState);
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

    //again, following code from https://www.youtube.com/watch?v=2mim059mqgw&t=196s
    private void showTrajectory(Vector2 velocity)
    {
        
        Vector3 position = transform.position;
        points.Clear();
        points.Add(position);
        
        while (true)
        {
            bool collision;
            (position, collision) = getNextPosition(position, velocity);
            points.Add(position);
            if (collision || points.Count >= maxCalculationSteps)
            {
                break;
            }
            velocity += Physics2D.gravity * timeStep;
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
        lineRenderer.Simplify(tolerance);
    }

    private (Vector2, bool) getNextPosition( Vector2 currentPoint, Vector2 velocity)
    {
        if (Physics.Raycast(currentPoint, velocity, out hit, velocity.magnitude * timeStep))
        {
            return (hit.point, true);
        }
        return (currentPoint + velocity * timeStep, false);
    }

}
