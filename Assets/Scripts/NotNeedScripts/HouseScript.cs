using UnityEngine;

public class HouseScript : MonoBehaviour
{
    private GameManager gam;
    public float scorePerSecond = 1f;
    bool isSelected;
    public SpriteRenderer Spr;
    public float price;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gam = FindFirstObjectByType<GameManager>();
        //gam.woodPerSecond += scorePerSecond;
        //if ()
    }

    // Update is called once per frame
    void Update()
    {
        //gam.wood += gam.woodPerSecond * Time.deltaTime;
        //GameManager.wood += GameManager.woodPerSecond * Time.deltaTime;
        if (Input.GetMouseButtonDown(0))
        {
            if (!isSelected)
            {
                //Spr.color = Color.green;
                isSelected = true;
            } else
            {
                //Spr.color = Color.white;
                isSelected = false;
            }
        }
    }
}
