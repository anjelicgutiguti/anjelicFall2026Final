using System.Globalization;
using UnityEngine;

public class SpawnTerrain : MonoBehaviour
{
    [SerializeField] int numberOfTrees = 250; // Number of trees to spawn

    public GameObject treePrefab; // Reference to the terrain prefab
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
        for(int i = 0; i < numberOfTrees; i++) 
        {
            //transform.GetChild(i);
            GameObject newObject = Instantiate(treePrefab, transform);
            newObject.transform.localPosition = Random.Range(0f, 1000f) * Vector3.right + Random.Range(0f, 1000f) * Vector3.forward;

            float xRandom = Random.Range(8.35f, 8.52f);
            float yRandom = Random.Range(8.35f, 8.52f);
            float zRandom = Random.Range(8.35f, 8.52f);
            Vector3 newScale = new Vector3(xRandom, yRandom, zRandom);
            newObject.transform.localScale = newScale;
            newObject.transform.localScale = Vector3.right * Random.Range(8.35f, 8.52f) + Vector3.forward * Random.Range(8.35f, 8.52f) + Vector3.up * Random.Range(8.35f, 8.52f); // Random scale between 3.9 and 4.3    
        }
        
        //Instantiate(treePrefab, new Vector3(0, 0, 0), Quaternion.identity);
        //Physics.OverlapSphere(transform.position, 10f);
    }
}
