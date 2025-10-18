using UnityEngine;

public class Follow : MonoBehaviour
{
    private RectTransform rect;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance?.Player == null)
        {
            return;
        }

        Vector3 playerScreenPosition = Camera.main.WorldToScreenPoint(GameManager.Instance.Player.transform.position);
        rect.position = playerScreenPosition;
    }
}
