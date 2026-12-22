using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class GameManagerOMG : MonoBehaviour
{
    public List<GameObject> windowForGrow = new List<GameObject>();
   // public List<TMP_Text> priceText = new List<TMP_Text>();
    //public List<TMP_Text> prices = new List<TMP_Text>();
    public static GameManagerOMG Instance { get; private set; }
    public float money = 0f;
    public float gifts;
    public float giftPerSec;
    public float giftPrice;
    public float moneyPerSec = 0f;
    public TMP_Text moneyText;
    public TMP_Text giftText;
    private float craftProgress = 0f;
    public bool isCraftingEnabled = true; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        money += moneyPerSec * Time.deltaTime;
        //float currentCost = giftPrice;
        if (isCraftingEnabled && money >= giftPrice && giftPerSec != 0f)
        {
            craftProgress += giftPerSec * Time.deltaTime;

            if (craftProgress >= 1f)
            {
                craftProgress -= 1f;
                money -= giftPrice;
                gifts += 1f;
            }
        }
        int horse = Mathf.FloorToInt(money);
        int moose = Mathf.FloorToInt(gifts);
        moneyText.text = "Дерева: " + horse;
        giftText.text = "Подарки: " + moose;
    }

    public void ToggleCrafting()
    {
        isCraftingEnabled = !isCraftingEnabled;
    }
}
