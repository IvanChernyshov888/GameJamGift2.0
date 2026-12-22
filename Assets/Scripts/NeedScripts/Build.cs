using UnityEngine;
using TMPro;

public class Build : MonoBehaviour
{
    public GameManagerOMG omg;
    public SpriteRenderer spr;
    public Sprite sprite;
    public int level;
    public float price;
    public TMP_Text priceText;
    public TMP_Text nameText;
    public TMP_Text levelText;
    public string name;
    public float moneyPlus;
    public float giftPlus;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spr = GetComponent<SpriteRenderer>();
        omg = FindFirstObjectByType<GameManagerOMG>();
    }

    // Update is called once per frame
    void Update()
    {
        int joy = Mathf.FloorToInt(price);
        priceText.text = "Цена: " + joy;
        nameText.text = name;
        levelText.text = "Уровень: " + level;
    }

    public void Grow()
    {
        if (omg.money >= price)
        {
            omg.money -= price;
            spr.sprite = sprite;
            level += 1;
            omg.moneyPerSec += moneyPlus;
            omg.giftPerSec += giftPlus;
            price *= 1.2f;
        }
    }
}
