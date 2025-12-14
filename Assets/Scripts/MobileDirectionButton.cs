using UnityEngine;
using UnityEngine.EventSystems;

public class MobileDirectionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Direction { Up, Down, Left, Right }
    public Direction direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (MobileInput.Instance == null) return;

        switch (direction)
        {
            case Direction.Up:
                MobileInput.Instance.SetVertical(1f);
                break;
            case Direction.Down:
                MobileInput.Instance.SetVertical(-1f);
                break;
            case Direction.Left:
                MobileInput.Instance.SetHorizontal(-1f);
                break;
            case Direction.Right:
                MobileInput.Instance.SetHorizontal(1f);
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (MobileInput.Instance == null) return;

        switch (direction)
        {
            case Direction.Up:
            case Direction.Down:
                MobileInput.Instance.SetVertical(0f);
                break;
            case Direction.Left:
            case Direction.Right:
                MobileInput.Instance.SetHorizontal(0f);
                break;
        }
    }
}
