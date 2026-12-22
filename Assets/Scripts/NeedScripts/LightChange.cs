using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightChange : MonoBehaviour
{
    public Light2D lig;
    public GameObject treeLight;
    public float speed = 0.01f;
    public int dayCount = 1;
    
    
    public float nightThreshold = 0.3f; 

    private Camera mainCam;
    private int lastDay = 1;

    void Start()
    {
        lig = GetComponent<Light2D>();
        mainCam = Camera.main;
    }

    void Update()
    {
        float cycleProgress = Time.time * speed;
        float t = Mathf.PingPong(cycleProgress, 1f);
        dayCount = Mathf.FloorToInt(cycleProgress / 2f) + 1;

        if (dayCount != lastDay)
        {
            lastDay = dayCount;
        }

        lig.intensity = Mathf.Lerp(0f, 1f, t);
        lig.color = Color.Lerp(Color.darkBlue, Color.white, t);

        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.Lerp(Color.black, Color.white, t);
        }

        
        if (treeLight != null)
        {
            bool isNight = t < nightThreshold;
            
            
            if (treeLight.activeSelf != isNight)
            {
                treeLight.SetActive(isNight);
            }
        }
    }
}
