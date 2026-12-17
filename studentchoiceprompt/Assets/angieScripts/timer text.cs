using JetBrains.Annotations;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class timertext : MonoBehaviour
{
    public float score = 0f;
    public float gameTimer = 180f;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI berrycountText;
    public GameObject myPlayer;
    public BerryCollector bc;
    public berry berry;
    public GameMenu menu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
   

    }

    // Update is called once per frame
    void Update()
    {
        berrycountText.text = score.ToString("0"); 
        timeText.text = gameTimer.ToString("0.00");

        if (score >= bc.maxBerry)
        {
            menu.Victory();
            return;
        }
        if (gameTimer > 0)
        { 
            gameTimer -= Time.deltaTime;
            if (gameTimer <= 0)
            {
                myPlayer.SetActive(false);
         
            }
        }

        
    }

    public void AddScore(float amount) 
    {
        score += amount;
        bc.berryCount += (int)amount; // Update the berry count in the BerryCollector script
    }
}
