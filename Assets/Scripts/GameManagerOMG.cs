using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class GameManagerOMG : MonoBehaviour
{
    public List<GameObject> windowForGrow = new List<GameObject>();
    public static GameManagerOMG Instance { get; private set; }
    public float money = 0f;
    public float moneyPerSec = 0f;
    public TMP_Text moneyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = 100f;
    }

    // Update is called once per frame
    void Update()
    {
        money += moneyPerSec * Time.deltaTime;
        int horse = Mathf.FloorToInt(money);
        moneyText.text = "Подарков: " + horse;
    }
}
