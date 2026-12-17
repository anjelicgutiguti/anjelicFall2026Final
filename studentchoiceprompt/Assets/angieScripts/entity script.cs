using UnityEngine;

public class entityscript : MonoBehaviour
{
    bool isDead = false;
    public Transform player;
    public float speed = 5f;
    public GameMenu menu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (!menu.IsPlaying || isDead || player == null)
            return;

        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(player.position - transform.position);
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDead)
        {
            if (!menu.IsPlaying)
                return;

            isDead = true;

            Debug.Log("Player is dead");

            menu.GameOver("YOU DIED");
        }
    }
}
