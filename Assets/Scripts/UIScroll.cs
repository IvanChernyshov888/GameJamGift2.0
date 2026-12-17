using UnityEngine;
using UnityEngine.UI;

public class UIScroll : MonoBehaviour
{
    private TilemapSystem ts;
    public Image im;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ts = FindFirstObjectByType<TilemapSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectBuyHouse()
    {
        if (!ts.isReadyBuild)
        {
            im.color = Color.green;
            ts.isReadyBuild = true;
        } else
        {
            im.color = Color.white;
            ts.isReadyBuild = false;
        }
    }
}
