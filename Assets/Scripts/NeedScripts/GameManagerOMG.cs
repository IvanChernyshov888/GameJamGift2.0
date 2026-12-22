using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;

public class GameManagerOMG : MonoBehaviour
{
    private LightChange lightScript;
    public List<GameObject> windowForGrow = new List<GameObject>();
    public Image sprrr;
   // public List<TMP_Text> priceText = new List<TMP_Text>();
    //public List<TMP_Text> prices = new List<TMP_Text>();
    public static GameManagerOMG Instance { get; private set; }
    public GameObject winScreen;
    public GameObject tutScreen;
    public GameObject gameOverScreen;
    bool isTut;
    public float money = 0f;
    public float gifts;
    public float giftPerSec;
    public float giftPrice;
    public float giftWinPurpose;
    public float moneyPerSec = 0f;
    public TMP_Text moneyText;
    public TMP_Text giftText;
    public TMP_Text dayText;
    bool isWin = true;
    private float craftProgress = 0f;
    public bool isCraftingEnabled = true; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = 0f;
        //sprrr = GetComponent<Image>();
        lightScript = FindFirstObjectByType<LightChange>();
        gameOverScreen.SetActive(false);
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
        moneyText.text = "" + horse;
        giftText.text = "" + moose;
        dayText.text = "День: " + lightScript.dayCount;
        if (gifts >= giftWinPurpose && isWin)
        {
            winScreen.SetActive(true);
            Time.timeScale = 0f;
        }
        if (lightScript.dayCount > 7 && gifts < giftWinPurpose)
        {
            gameOverScreen.SetActive(true);
        }
    }

    public void ToggleCrafting()
    {
        isCraftingEnabled = !isCraftingEnabled;
        if (isCraftingEnabled) 
        {
            sprrr.color = Color.white;
        } else 
        {
            sprrr.color = Color.black;
        }
    }

    public void ContinueAfterWin()
    {
        winScreen.SetActive(false);
        Time.timeScale = 1f;
        isWin = false;
    }

    public void Tutorial()
    {
        if (!isTut)
        {
            tutScreen.SetActive(true);
            isTut = true;
        } else
        {
            tutScreen.SetActive(false);
            isTut = false;
        }
    }
}
