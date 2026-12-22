using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightChange : MonoBehaviour
{
    public Light2D lig;
    public float speed = 0.01f;
    public int dayCount = 1;
    private Camera mainCam;
    private int lastDay = 1;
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
        float cycleProgress = Time.time * speed;
        
        // Значение от 0 (ночь) до 1 (день) и обратно
        float t = Mathf.PingPong(cycleProgress, 1f);

        // Считаем дни: каждые 2.0f прогресса прибавляют 1 день
        dayCount = Mathf.FloorToInt(cycleProgress / 2f) + 1;

        // Если наступил новый день — можно выполнить какое-то действие один раз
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
    }
}
