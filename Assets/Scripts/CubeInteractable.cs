using UnityEngine;

public class CubeInteractable : MonoBehaviour, IInteractable
{
	[SerializeField] private Color hoverColor = Color.yellow;
    private Material mat;
    private Color originalColor;

	private void Awake()
    {
        mat = GetComponent<Renderer>().material;
        originalColor = mat.color;
    }

    public void Interact()
    {
        Debug.Log("cube interacted");
        Destroy(gameObject);
    }

    public void OnHover() => mat.color = hoverColor;
    public void OnHoverExit() => mat.color = originalColor;
}
