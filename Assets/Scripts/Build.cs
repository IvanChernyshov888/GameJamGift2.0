using UnityEngine;

public class Build : MonoBehaviour
{
    public GameManagerOMG omg;
    public SpriteRenderer spr;
    public Sprite sprite;
    public int level;
    public float price;
    public float moneyPlus;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spr = GetComponent<SpriteRenderer>();
        omg = FindFirstObjectByType<GameManagerOMG>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Grow()
    {
        if (omg.money >= price)
        {
            omg.money -= price;
            spr.sprite = sprite;
            level += 1;
            omg.moneyPerSec += moneyPlus;
            price *= 1.2f;
        }
    }
}
