using UnityEngine;

[RequireComponent(typeof(CanvasGroup))] 
public class BerryRadar : MonoBehaviour
{
    public Transform player;
    public Transform cameraTarget;

    public RectTransform radar;
    public RectTransform berryDot;

    public float detectionRadius = 50f;

    private berry[] berries;
    private RectTransform[] dots;
    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0f;

        berries = FindObjectsByType<berry>(  FindObjectsSortMode.None );
     
        dots = new RectTransform[berries.Length];

        berryDot.gameObject.SetActive(false);

        for (int i = 0; i < berries.Length; i++)
        {
            dots[i] = Instantiate(berryDot, radar);

            dots[i].anchorMin = new Vector2(0.5f, 0.5f);
            dots[i].anchorMax = new Vector2(0.5f, 0.5f);
            dots[i].pivot = new Vector2(0.5f, 0.5f);

            dots[i].gameObject.SetActive(false);
        }
    }

    void LateUpdate()
    {
        // Hide radar when gameplay is paused
        if (Time.timeScale == 0f)
        {
            canvasGroup.alpha = 0f;
            return;
        }

        canvasGroup.alpha = 1f;

        if (detectionRadius <= 0f)
            return;

        float radarSize = Mathf.Min( radar.rect.width,radar.rect.height  ) / 2f - 8f;
      
        // Use only horizontal camera rotation
        Quaternion cameraRotation = Quaternion.Euler( 0f,cameraTarget.eulerAngles.y,0f);
  
        for (int i = 0; i < berries.Length; i++)
        {
            // Hide collected strawberries
            if (berries[i] == null ||!berries[i].gameObject.activeInHierarchy) 
            {
                dots[i].gameObject.SetActive(false);
                continue;
            }

            // Calculate distance from player
            Vector3 offset = berries[i].transform.position- player.position;

            offset.y = 0f;

            // Check detection radius
            if (offset.magnitude <= detectionRadius)
            {
                Vector3 direction = Quaternion.Inverse(cameraRotation)* offset;
                

                // Convert world position to radar position
                dots[i].anchoredPosition =new Vector2(direction.x, direction.z) / detectionRadius * radarSize;
                
                dots[i].gameObject.SetActive(true);
            }
            else
            {
                dots[i].gameObject.SetActive(false);
            }
        }
    }
}