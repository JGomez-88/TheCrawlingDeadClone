using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    private Image backPanel;
    private Image knob;

    public Vector3 InputDirection { get; set; }
    // Start is called before the first frame update
    private void Start()
    {
        backPanel = GetComponent<Image>();
        knob = transform.GetChild(0).GetComponent<Image>();
    }

    public virtual void OnDrag(PointerEventData pointerEventData)
    {
        Vector2 pos = Vector2.zero;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(backPanel.rectTransform,
            pointerEventData.position,
            pointerEventData.pressEventCamera,
            out pos))
        {
            pos.x = (pos.x / backPanel.rectTransform.sizeDelta.x);
            pos.y = (pos.y / backPanel.rectTransform.sizeDelta.y);

            float x = (backPanel.rectTransform.pivot.x == 1) ?
                pos.x * 2 + 1 : pos.x * 2 - 1;
            float y = (backPanel.rectTransform.pivot.y == 1) ?
                pos.y * 2 + 1 : pos.y * 2 - 1;

            InputDirection = new Vector3(x, 0, y);
            InputDirection = (InputDirection.magnitude > 1) ?
                InputDirection.normalized : InputDirection;

            knob.rectTransform.anchoredPosition =
               new Vector3(InputDirection.x * (backPanel.rectTransform.sizeDelta.x / 3),
                   InputDirection.z * (backPanel.rectTransform.sizeDelta.y / 3));
        }
    }
    public virtual void OnPointerDown(PointerEventData pointerEventData)
    {
        OnDrag(pointerEventData);
    }
    public virtual void OnPointerUp(PointerEventData pointerEventData)
    {
        InputDirection = Vector3.zero;
        knob.rectTransform.anchoredPosition = Vector3.zero;
    }
}

