using UnityEngine;

public class ThirdPersonCam : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public Transform player;
    public float verticalOffset;
    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.transform.position + new Vector3(0.304307f, verticalOffset, -0.56365f);
    }
}
