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
        bool runPressed = Input.GetKey("left shift");

        if (forwardPressed && !runPressed && velocityZ < 1.0f)
        {
            velocityZ += 1.0f * Time.deltaTime;
        }
        else if(forwardPressed && runPressed && velocityZ < 2.0f)
        {
            velocityZ += 1.5f * Time.deltaTime;
        }
        else if(velocityZ > 0 && velocityZ > 0.0f)
        {
            velocityZ -= 1.0f * Time.deltaTime;
        }
        
        if (leftPressed && !rightPressed && velocityX > -2.0f)
        {
            velocityX -= 3f * Time.deltaTime;
        }
        else if (rightPressed && !leftPressed && velocityX < 2.0f)
        {
            velocityX += 3f * Time.deltaTime;
        }
        else if (leftPressed && rightPressed && (velocityX > 0 || velocityX < 0))
        {
            if (velocityX > 0)
            {
                velocityX -= 3.0f * Time.deltaTime;
            }
            else
            {
                velocityX += 3.0f * Time.deltaTime;
            }
        }
        else if (velocityX > 0 || velocityX < 0)
        {
            if (velocityX > 0)
            {
                velocityX -= 3.0f * Time.deltaTime;
            }
            else
            {
                velocityX += 3.0f * Time.deltaTime;
            }
        }

        Vector3 movement = new Vector3(0.0f, 0.0f, velocityZ);
        //controller.Move(3f * movement * Time.deltaTime);
        transform.Translate(0, 0, velocityZ * Time.deltaTime * 1, Space.Self);
	    transform.Rotate(0, velocityX * Time.deltaTime * 80, 0);
        animator.SetFloat(VelocityXHash, velocityX);
        animator.SetFloat(VelocityZHash, velocityZ);
    }
}
