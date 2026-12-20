using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable {
	void Interact();
	void OnHover();
	void OnHoverExit();
}

public class InteractionSystem : MonoBehaviour {
	public PlayerInput playerInput;
	public Transform playerTransform;
	private bool canInteract = false;
	private bool hovering = false;
	private IInteractable currentInteractable = null;

	public void OnInteract() {
		Debug.Log("tried interacting");
		if (canInteract && currentInteractable is not null)
			currentInteractable.Interact();
	}
    void Update() {
		RaycastHit hit;
		if (Physics.Raycast(playerTransform.position, playerTransform.forward, out hit, 3.0f /*distance*/)) {
			canInteract = hit.collider.TryGetComponent(out IInteractable newInteractable);
			if (hovering) {
				if (!canInteract || newInteractable != currentInteractable) {
					if (currentInteractable is not null)
						currentInteractable.OnHoverExit();
					hovering = false;
				}
			}

			if (!hovering)
				if (canInteract) {
					newInteractable.OnHover();
					hovering = true;
				}
			currentInteractable = newInteractable;
		} else {
			hovering = false;
			if (currentInteractable is not null)
				currentInteractable.OnHoverExit();
		}

		if (Keyboard.current.eKey.wasPressedThisFrame)
			OnInteract();
    }
}
