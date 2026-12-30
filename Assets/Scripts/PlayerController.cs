using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
	public float gravity = -20.0f;
	public float groundedStickForce = -2.0f;
	float verticalVelocity;

    public Vector3 walkAcc = new Vector3(3.5f, 0.0f, 1.0f);
    public Vector3 runAcc = new Vector3(8.0f, 0.0f, 3.0f);
	public Vector3 maxSpeed = new Vector3(2.0f, 0.0f, 4.0f);
	public Vector3 dragDecel = new Vector3(4.0f, 0.0f, 6.0f);
	public float backAcc = 1.0f;

	Vector3 velocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Animator animator;
    private int VelocityXHash;
    private int VelocityZHash;

	Vector3 rawInputMovement;
	Vector2 rawInputLook;
	public PlayerInput playerInput;
	bool isRunning = false;
	bool movingBack = false;

//there are two ways to do the new input system, one uses InputValue and one uses CallbackContext (Unity Events). The latter is a little harder to set up but lets u handle release events as well. we're using the simpler one for now. it's important that the name of the function matches what u named the the thing in the settings (it failed silently when it was OnMovement instead).
    public void OnMove(InputValue value) {
		Debug.Log("detected movement");
	    Vector2 inputMovement = value.Get<Vector2>();
	    rawInputMovement = new Vector3(inputMovement.x, 0, inputMovement.y);
		movingBack = inputMovement.y < 0;
    }

	public void OnSprint(InputValue value) {
		//Debug.Log("isRunning");
		isRunning = value.isPressed && !movingBack;
	}

    public void OnAttack(InputValue value) {
			Debug.Log("Tried to attack");
    }

	public void OnDeltaLook(InputValue value) {
		Debug.Log("detected delta look");
	    rawInputLook = value.Get<Vector2>() / 10.0f;
	}

	public void OnKbLook(InputValue value) {
		Debug.Log("detected kb look");
	    rawInputLook = value.Get<Vector2>();
	}

    public CharacterController controller;
    void Start()
    {
		if (controller == null)
			controller = GetComponent<CharacterController>();
		Cursor.lockState = CursorLockMode.Locked;
        animator = GetComponent<Animator>();
        VelocityXHash = Animator.StringToHash("VelocityX");
        VelocityZHash = Animator.StringToHash("VelocityZ");
    }

	float zMaxSpeed = 4.0f;
    // Update is called once per frame
    void Update()
    {
		float angleMultiplier = 80.0f;
		Vector3 acc = isRunning ? runAcc : walkAcc;
		//Debug.Log($"{acc.x}, {acc.z}");
        zMaxSpeed = isRunning
        ? maxSpeed.z
        : Mathf.MoveTowards(zMaxSpeed, 1.0f, dragDecel.z * Time.deltaTime);

        float BackwardsSpeed = -1f;
        float BackAcc = 1.0f;

        if (!movingBack)
            velocity.z += rawInputMovement.z * acc.z * Time.deltaTime;
		else {
            if (velocity.z > BackwardsSpeed) {
                if (velocity.z > 0)
                    velocity.z -= dragDecel.z * 2 * Time.deltaTime;
                else
                    velocity.z -= BackAcc * Time.deltaTime;
            }
            velocity.x = Mathf.MoveTowards(velocity.x, 0.0f, dragDecel.x * 1.5f * Time.deltaTime);
            if (velocity.x == 0)
            {
                    transform.Rotate(0, -rawInputMovement.x * angleMultiplier * Time.deltaTime, 0);
            }
		}
		if (rawInputMovement.x != 0.0f) //bad to compare floats with equals to? should be fine here
			velocity.x += rawInputMovement.x * acc.x * Time.deltaTime;
		else
            velocity.x = Mathf.MoveTowards(velocity.x, 0.0f, dragDecel.x * Time.deltaTime);

        if (rawInputMovement.z == 0) {
			float decel = (velocity.z < 0) ? 0.9f : dragDecel.z;
			velocity.z = Mathf.MoveTowards(velocity.z, 0.0f, decel * Time.deltaTime);
        }

        velocity.z = Mathf.Clamp(velocity.z, BackwardsSpeed, zMaxSpeed);
        velocity.x = Mathf.Clamp(velocity.x, -maxSpeed.x, +maxSpeed.x);

		//transform.Translate(0, 0, velocity.z * Time.deltaTime, Space.Self);
		//transform.Translate(velocity.x * Time.deltaTime, 0, 0, Space.Self);
		if (controller.isGrounded && verticalVelocity < 0.0f)
			verticalVelocity = groundedStickForce;
		else
			verticalVelocity += gravity * Time.deltaTime;

		Vector3 worldMove = transform.TransformDirection(new Vector3(velocity.x, 0.0f, velocity.z));
		worldMove.y = verticalVelocity;
		controller.Move(worldMove * Time.deltaTime);


		transform.Rotate(0, rawInputLook.x * angleMultiplier * Time.deltaTime, 0);
		animator.SetFloat(VelocityXHash, velocity.x);
		animator.SetFloat(VelocityZHash, velocity.z);
    }
	public float pushPower = 10.0f;

	void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody body = hit.collider.attachedRigidbody;
		if (body == null || body.isKinematic)
			return;

		// Don't push objects we're standing on
		if (hit.moveDirection.y < -0.3f)
			return;

		Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
		body.linearVelocity = pushDir * pushPower;
		//TODO: CHANGE FROM VELOCITY CHANGER TO IMPULSE or... adjust for mass by dividing by it
		//USE addImpulse
	}
}
