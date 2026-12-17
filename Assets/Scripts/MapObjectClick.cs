using UnityEngine;
using UnityEngine.EventSystems;

public class MapObjectClick : MonoBehaviour, IPointerClickHandler
{
    


    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            
        }
    }
}