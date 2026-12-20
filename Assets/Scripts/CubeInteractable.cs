using UnityEngine;

public class CubeInteractable : MonoBehaviour, IInteractable
{
    public void Interact() {
	Debug.Log("cube interacted");
	Destroy(gameObject);
	Debug.Log("cube destroyed :fire:");
    }
}
