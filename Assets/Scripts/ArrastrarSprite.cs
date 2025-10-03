using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastrarSprite : MonoBehaviour, IDragHandler
{
    public void OnDrag(PointerEventData eventData)
    {
        // Mueve el sprite con el mouse o toque
        transform.position = Input.mousePosition;
    }
}
