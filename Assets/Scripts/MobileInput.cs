using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance { get; private set; }

    private float horizontal;
    private float vertical;

    public float Horizontal => horizontal;
    public float Vertical => vertical;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetHorizontal(float value)
    {
        horizontal = value;
    }

    public void SetVertical(float value)
    {
        vertical = value;
    }
}
