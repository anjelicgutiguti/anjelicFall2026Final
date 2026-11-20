using UnityEngine;

public class berrybush_spawning : MonoBehaviour
{

    [SerializeField] int numberOfBushes = 50; // Number of trees to spawn

    public GameObject bushPrefab; // Reference to the terrain prefab
                                  // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    [ContextMenu("Engine Test")]
    public void EngineTest()
    {
        Debug.Log("Running");
        for (int i = 0; i < numberOfBushes; i++)
        {
            //transform.GetChild(i);
            GameObject newObject = Instantiate(bushPrefab, transform);
            newObject.transform.localPosition = Random.Range(0f, 1000f) * Vector3.right + Random.Range(0f, 1000f) * Vector3.forward;
            newObject.transform.localScale = Vector3.one * Random.Range(0.19f, 0.3f); // Random scale between 0.19 and 0.3
        }

    }
}
