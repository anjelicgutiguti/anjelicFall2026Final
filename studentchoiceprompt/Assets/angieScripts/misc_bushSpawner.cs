using UnityEngine;

public class misc_bushSpawner : MonoBehaviour
{
    [SerializeField] int numberOfmiscBushes = 80; // Number of trees to spawn

    public GameObject miscBushPrefab; // Reference to the terrain prefab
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
        for (int i = 0; i < numberOfmiscBushes; i++)
        {
            //transform.GetChild(i);
            GameObject newObject = Instantiate(miscBushPrefab, transform);
            newObject.transform.localPosition = Random.Range(0f, 1000f) * Vector3.right + Random.Range(0f, 1000f) * Vector3.forward;
            newObject.transform.localScale = Vector3.one * Random.Range(0.9f, 1.5f); // Random scale between 0.9 and 1.5
        }
    }
}