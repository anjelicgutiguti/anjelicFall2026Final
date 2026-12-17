using UnityEditor;
using UnityEngine;

public class walking_vision : MonoBehaviour
{
    public float speed = 10.0f;

    public float sensitivity = 10.0f;

    public Rigidbody rb;
    public BerryCollector bc;
    public Animator anim;
    public Transform cameraTarget;
    public float mouseSensitivity = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        bc = GetComponent<BerryCollector>();
        bc.berryCount = 10;
 
    }
    

    // Update is called once per frame
    void Update()
    {
        float vert = Input.GetAxis("Vertical") * speed;
        float hori = Input.GetAxis("Horizontal") * speed;
        Vector3 movement = cameraTarget.forward * vert
                  + cameraTarget.right * hori;

        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y,movement.z);
          
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;

        cameraTarget.Rotate(0f, mouseX, 0f, Space.World);
        anim.transform.rotation = Quaternion.Euler(0f,cameraTarget.eulerAngles.y, 0f);
   
        anim.SetFloat("Blend", new Vector2(hori, vert).magnitude); 

       
    }

    
}
