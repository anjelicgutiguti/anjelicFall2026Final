using Unity.VisualScripting;
using UnityEngine;

public class berry : MonoBehaviour
{  
    bool isCollected = false;
    public timertext tt;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       tt = FindFirstObjectByType<timertext>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected) 
        {
            isCollected = true;
            Debug.Log("Berry collected!");
            // Add code here to handle the collection of the berry, such as updating the player's score or inventory
            Destroy(gameObject); // Destroy the berry object after collection
            tt.score += 1; // Increment the score by 1 when the berry is collected
        }
        }
// Update is called once per frame
    void Update()
    {
        
    }
}


    