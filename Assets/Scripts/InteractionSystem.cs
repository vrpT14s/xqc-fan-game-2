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

	public float interactDistance = 3.0f;
	public float sphereRadius = 0.35f;
	public LayerMask interactMask = ~0;

	public void OnInteract() {
		Debug.Log("tried interacting");
		if (canInteract && currentInteractable is not null)
			currentInteractable.Interact();
	}
	void Update() {
		IInteractable hitInteractable = null;
		Vector3 origin = playerTransform.position;
		Vector3 forward = playerTransform.forward;

		// 1. Sweep forward for things slightly out
		bool hitSomething = Physics.SphereCast(
			origin,
			sphereRadius,
			forward,
			out RaycastHit hit,
			interactDistance,
			interactMask,
			QueryTriggerInteraction.Ignore
		);

		if (hitSomething)
		{
			hit.collider.TryGetComponent(out hitInteractable);
		}
		else
		{
			// 2. Catch cubes already overlapping the start sphere / right in your face
			Collider[] nearby = Physics.OverlapSphere(
				origin + forward * (sphereRadius * 0.75f),
				sphereRadius,
				interactMask,
				QueryTriggerInteraction.Ignore
			);

			foreach (Collider col in nearby)
			{
				if (col.TryGetComponent(out hitInteractable))
					break;
			}
		}

		canInteract = hitInteractable != null;

		if (hitInteractable != currentInteractable)
		{
			if (currentInteractable != null)
				currentInteractable.OnHoverExit();

			currentInteractable = hitInteractable;
			hovering = currentInteractable != null;

			if (hovering)
				currentInteractable.OnHover();
		}

		if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
			OnInteract();
	}
}
    //void Update() {
	//	//if (Physics.Raycast(playerTransform.position, playerTransform.forward, out hit, 3.0f /*distance*/)) {
	//	if (Physics.SphereCast(
	//			playerTransform.position,
	//			sphereRadius,
	//			playerTransform.forward,
	//			out RaycastHit hit,
	//			interactDistance,
	//			interactMask,
	//			QueryTriggerInteraction.Ignore)) {
	//		canInteract = hit.collider.TryGetComponent(out IInteractable newInteractable);
	//		if (hovering) {
	//			if (!canInteract || newInteractable != currentInteractable) {
	//				if (currentInteractable is not null)
	//					currentInteractable.OnHoverExit();
	//				hovering = false;
	//			}
	//		}

	//		if (!hovering)
	//			if (canInteract) {
	//				newInteractable.OnHover();
	//				hovering = true;
	//			}
	//		currentInteractable = newInteractable;
	//	} else {
	//		hovering = false;
	//		if (currentInteractable is not null)
	//			currentInteractable.OnHoverExit();
	//	}

	//	if (Keyboard.current.eKey.wasPressedThisFrame)
	//		OnInteract();
    //}
