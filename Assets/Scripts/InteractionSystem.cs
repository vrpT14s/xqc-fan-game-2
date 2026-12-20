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
	void Update()
	{
		IInteractable hitInteractable = null;

		Vector3 origin = playerTransform.position + Vector3.up * 0.3f;
		Vector3 halfExtents = new Vector3(sphereRadius, sphereRadius * 1.5f, sphereRadius * 0.5f);
		Quaternion orientation = playerTransform.rotation;

		bool hitSomething = Physics.BoxCast(
				origin,
				halfExtents,
				playerTransform.forward,
				out RaycastHit hit,
				orientation,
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
			Collider[] nearby = Physics.OverlapBox(
					origin + playerTransform.forward * (interactDistance * 0.35f),
					halfExtents,
					orientation,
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
