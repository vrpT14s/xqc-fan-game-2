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

	float xAcc = 3.0f;
	float zAcc = runPressed ? 1.5f : 1.0f;
	float xMaxSpeed = 2.0f;
	float zMaxSpeed = runPressed ? 2.0f : 1.0f;
	float zDragAcc = 2.0f;
	float xDragAcc = 3.0f;


	if (forwardPressed)
	    velocityZ += zAcc * Time.deltaTime;
	else
	    velocityZ -= zDragAcc * Time.deltaTime;
	    
	if (leftPressed)
	    velocityX -= xAcc * Time.deltaTime;
	if (rightPressed)
	    velocityX += xAcc * Time.deltaTime;
	if (!leftPressed && !rightPressed)
	    velocityX -= Mathf.Sign(velocityX) * xDragAcc * Time.deltaTime;

	velocityX = Mathf.Clamp(velocityX, -xMaxSpeed, +xMaxSpeed);
	velocityZ = Mathf.Clamp(velocityZ, 0, +zMaxSpeed);
	
        Vector3 movement = new Vector3(0.0f, 0.0f, velocityZ);
        //controller.Move(3f * movement * Time.deltaTime);
        transform.Translate(0, 0, velocityZ * Time.deltaTime, Space.Self);

	float angleMultiplier = 80;
	transform.Rotate(0, velocityX * Time.deltaTime * angleMultiplier, 0);
        animator.SetFloat(VelocityXHash, velocityX);
        animator.SetFloat(VelocityZHash, velocityZ);
    }
}
