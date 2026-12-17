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
       tt.menu.PlayBerrySound();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected) 
        {
          
            isCollected = true;
   
            Destroy(gameObject);
            // Destroy the berry object after collection
            tt.score += 1; // Increment the score by 1 when the berry is collected
            tt.menu.PlayBerrySound();
        }
        }
// Update is called once per frame
    void Update()
    {
        
    }
}


    