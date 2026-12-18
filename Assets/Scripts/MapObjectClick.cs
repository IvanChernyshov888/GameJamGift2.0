using UnityEngine;
using UnityEngine.EventSystems;

public class MapObjectClick : MonoBehaviour, IPointerClickHandler
{
    public GameManagerOMG gog;
    [SerializeField] bool isClicked;
    public int index;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (!isClicked)
            {
                Debug.Log("gdfjkg");
                gog.windowForGrow[index].SetActive(true);
                isClicked = true;
            }
            else
            {
                Debug.Log("dfgdf");
                gog.windowForGrow[index].SetActive(false);
                isClicked = false;
            }
        } 
    }
}