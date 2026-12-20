using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable {
	void Interact();
	//void OnHover();
	//void OnHoverExit();
}

public class InteractionSystem : MonoBehaviour {
	public PlayerInput playerInput;
	public Transform playerTransform;
	private bool canInteract = false;
	private IInteractable currentInteractable = null;

	public void OnInteract() {
		Debug.Log("tried interacting");
		if (canInteract && currentInteractable is not null)
			currentInteractable.Interact();
	}
    void Update() {
		RaycastHit hit;
		currentInteractable = null;
		if (Physics.Raycast(playerTransform.position, playerTransform.forward, out hit, 3.0f /*distance*/))
			canInteract = hit.collider.TryGetComponent(out currentInteractable);

		if (Keyboard.current.eKey.wasPressedThisFrame)
			OnInteract();
    }
}
