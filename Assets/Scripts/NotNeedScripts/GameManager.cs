using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 
using System.Collections.Generic;
using TMPro;
using System;

[Serializable]
public class Bildings 
{
    public string name;
    public float scorePerSec;
    public float price;
    public string function;
    public Button but;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public List<Bildings> bildings = new List<Bildings>();
    public float wood;
    public TMP_Text woodText;
    public float woodPerSecond = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wood = 0;
        woodText.text = "" + wood;
    }

    // Update is called once per frame
    void Update()
    {
        wood += woodPerSecond * Time.deltaTime;
        woodText.text = "" + wood;
    }

    void OnEnable()
    {

        //bildings[].but.onClick.AddListener();
    }

    void OnDisable()
    {
        //bildings[].but.onClick.AddListener();
    }

    void Buy()
    {
        
    }

}
