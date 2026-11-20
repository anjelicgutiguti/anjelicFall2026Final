using Unity.VisualScripting;
using UnityEngine;

public class berry : MonoBehaviour
{  
    bool isCollected = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;
            Debug.Log("Berry collected!");
            // Add code here to handle the collection of the berry, such as updating the player's score or inventory
            Destroy(gameObject); // Destroy the berry object after collection
            }
        }
// Update is called once per frame
    void Update()
    {
        
    }
}


    