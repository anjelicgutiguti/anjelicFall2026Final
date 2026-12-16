using UnityEngine;

public class entityscript : MonoBehaviour
{
    bool isDead = false;
    public Transform player;
    public float speed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDead)
            isDead = true;
        Debug.Log("player is dead");
        Destroy(gameObject);
            
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
