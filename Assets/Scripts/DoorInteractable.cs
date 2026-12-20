using UnityEngine;

public class DoorInteractable : MonoBehaviour, IInteractable
{
	bool open = false;
	public float openAngle = 90f;
	public float openSpeed = 2f;
	private Quaternion _closedRotation;
	private Quaternion _openRotation;
	private Coroutine _currentCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		_closedRotation = transform.rotation;
		_openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Interact() {
		Debug.Log("door supposed to toggle");
		open = !open;
		transform.rotation = open ? _openRotation : _closedRotation;
    }
    public void OnHover() {}
    public void OnHoverExit() {}
}
