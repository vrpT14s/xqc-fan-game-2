using Unity.SmartStrings.PersistentVariables;
using UnityEngine;
using UnityEngine.UI;

public class CubeSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public GameObject Cube;
    public float nextSpawnTime = 0.5f;
    public float spawnDelay = 0.5f;
    void Update()
    {
        GameObject NewCube;
        var offset = new Vector3(0.0f,0.8f, 0.0f);
        bool buttonPressed = Input.GetKeyDown("e");
        if (buttonPressed && Time.time >= nextSpawnTime)
        {
            nextSpawnTime = Time.time + spawnDelay;
            NewCube = Instantiate(Cube, transform.position + offset, Quaternion.identity);
        }
            

    }
}
