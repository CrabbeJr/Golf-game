
using UnityEngine;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine.UIElements;

//The following script has the functionality of the ball's movement,
//its aim line and the collision with the hole. 


public class golfBall_behaviour : MonoBehaviour
{

    //initialising rigidbody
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
    [SerializeField] private float forceMult; //serialized for inspector variable editing requirnment.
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


   //gameobjects refrence within later code
    [SerializeField] private GameObject levelComplete;

    private void Awake()
    {
        //getting the ball's rigidbody and its line renderer.
        rb = GetComponent<Rigidbody2D>();     
        lineRenderer = GetComponent<LineRenderer>();   
    }

    private void shootBall(ref State currentState)
    {
        //this function checks what state the ball is in and shoots it accordingly (normal shot if on fairway, only x axis if on green, etc)

        if (currentState == State.DEFAULT || currentState == State.STICKY) {

            if (currentState == State.STICKY)
            {
                //keeps ball in place for when on sticky surface
                transform.position = prevPos;
                rb.linearVelocity = Vector2.zero;
            }

            if (Input.GetMouseButtonDown(0) && !(initAimGot)) 
                    {
                        //saves the initial mouse position for where the player wants to aim
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        initAim = new Vector2(mousePos.x, mousePos.y);
                        initAimGot = true;
                    }

                    else if (Input.GetMouseButton(0))
                    {
                        //gets the final position of the aim, then calculates the vector of where the ball will go and renders it with "showTrajectory"
                        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        finalAim = new Vector2(mousePos.x, mousePos.y);
                        realAim = (initAim - finalAim);
                        realAim = new Vector2(Mathf.Clamp(realAim.x, -1.2f, 1.2f), Mathf.Clamp(realAim.y, -0.6f, 1.6f));
                        showTrajectory(realAim*forceMult);
                    }

                    else if (Input.GetMouseButtonUp(0))
                    {
                        //clears line renderer and shoots ball
                        lineRenderer.positionCount = 0;
                        initAimGot = false;
                        rb.linearVelocity = (realAim * forceMult);
                        currentState = State.MOVING;
                    }
            }

            else 
            {

                //the following is just the same with the exception that the ball does not have vertical movement.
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
        //runs shootball function. I did originally have a switch case, but I realised I'd accidentaly made another state machine
        //within the "shootBall()" function so I only need the one.
        shootBall(ref currentState);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {   

        //checking the collider has a material
        if (collision.collider.sharedMaterial == null) 
        {
           return; 
        }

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

            if (currentState != State.GREEN)
            {
                //added as ball wont be going up in air if on green - just a straight line is needed.
                velocity += Physics2D.gravity * timeStep;
            }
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
