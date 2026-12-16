using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Bildings 
{
    public string name;
    public float scorePerSec;
    public float price;
    
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float wood;
    public TMP_Text woodText;
    public float woodPerSecond = 1;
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
        if (wood >= 10f)
        {
            woodText.color = Color.green;
        }
    }




}
