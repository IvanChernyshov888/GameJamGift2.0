using UnityEngine;

public class HouseScript : MonoBehaviour
{
    public GameManager gam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gam.wood += gam.woodPerSecond * Time.deltaTime;
    }
}
