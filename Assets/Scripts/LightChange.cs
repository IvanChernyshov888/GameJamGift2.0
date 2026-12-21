using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightChange : MonoBehaviour
{
    public Light2D lig;
    public float speed = 0.01f;
    private Camera mainCam;
    //public float curValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lig = GetComponent<Light2D>();
        mainCam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);

        
        lig.intensity = Mathf.Lerp(0f, 1f, t);
        lig.color = Color.Lerp(Color.darkBlue, Color.white, t);
        if (mainCam != null)
        {
            mainCam.backgroundColor = Color.Lerp(Color.black, Color.white, t);
        }
    }
}
