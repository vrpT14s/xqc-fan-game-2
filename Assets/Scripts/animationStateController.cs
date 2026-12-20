using UnityEngine;

public class animationStateController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Animator animator;
    float velocityZ = 0.0f;
    float velocityX = 0.0f;
    public float acceleration = 0.1f;
    public float deceleration = 0.5f;
    int VelocityXHash;
    int VelocityZHash;
    float zMaxSpeed = 1.0f;

    public CharacterController controller;
    void Start()
    {
        animator = GetComponent<Animator>();
        //some reason increases performance
        VelocityXHash = Animator.StringToHash("VelocityX");
        VelocityZHash = Animator.StringToHash("VelocityZ");
    }

    // Update is called once per frame
    void Update()
    {
        bool forwardPressed = Input.GetKey("w");
        bool leftPressed = Input.GetKey("a");
        bool rightPressed = Input.GetKey("d");
        bool backPressed = Input.GetKey("s");
        bool runPressed = Input.GetKey("left shift");

        float xAcc = 3.0f;
        float zAcc = runPressed ? 3.0f : 1.0f;
        float xMaxSpeed = 2.0f;
        float zDragAcc = 2.0f;
        
        zMaxSpeed = runPressed 
        ? 2.0f 
        : Mathf.MoveTowards(zMaxSpeed, 1.0f, zDragAcc * Time.deltaTime);
        
        float xDragAcc = 3.0f;
        float BackwardsSpeed = -0.8f;
        float BackAcc = 1.0f;
        float angleMultiplier = 80;

        if (forwardPressed)
            velocityZ += zAcc * Time.deltaTime;
        if (leftPressed)
            velocityX -= xAcc * Time.deltaTime;
        if (rightPressed)
            velocityX += xAcc * Time.deltaTime;
        if (!leftPressed && !rightPressed)
            velocityX = Mathf.MoveTowards(velocityX, 0.0f, xDragAcc * Time.deltaTime);
        if (backPressed)
        {
            if (velocityZ > BackwardsSpeed)
            {
                if (velocityZ > 0)
                    velocityZ -= zDragAcc * 2 * Time.deltaTime;
                else
                    velocityZ -= BackAcc * Time.deltaTime;
            }
            velocityX = Mathf.MoveTowards(velocityX, 0.0f, xDragAcc * 1.5f * Time.deltaTime);
            if (velocityX == 0)
            {
                if (leftPressed)
                    transform.Rotate(0, angleMultiplier * Time.deltaTime, 0);
                if (rightPressed)
                    transform.Rotate(0, -angleMultiplier * Time.deltaTime, 0);
            }
            
        }
        if (!forwardPressed && !backPressed)
        {
            if (velocityZ < 0)
                velocityZ = Mathf.MoveTowards(velocityZ, 0.0f, 0.9f * Time.deltaTime);
            else
                velocityZ = Mathf.MoveTowards(velocityZ, 0.0f, zDragAcc * Time.deltaTime);
        }
            

        velocityZ = Mathf.Clamp(velocityZ, BackwardsSpeed, zMaxSpeed);
        velocityX = Mathf.Clamp(velocityX, -xMaxSpeed, +xMaxSpeed);
        
        //Vector3 movement = new Vector3(0.0f, 0.0f, velocityZ);
        //controller.Move(3f * movement * Time.deltaTime);
            transform.Translate(0, 0, velocityZ * Time.deltaTime, Space.Self);
            transform.Translate(velocityX * Time.deltaTime, 0, 0, Space.Self);

        
            animator.SetFloat(VelocityXHash, velocityX);
            animator.SetFloat(VelocityZHash, velocityZ);
    }
}
