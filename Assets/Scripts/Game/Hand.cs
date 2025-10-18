using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private bool isLeft;
    [SerializeField] public SpriteRenderer spriter;

    private SpriteRenderer playerSprite;

    private readonly Vector3 rightPos = new Vector3(0.35f, -0.15f, 0f);
    private readonly Vector3 rightPosReverse = new Vector3(-0.15f, -0.15f, 0f);
    private readonly Quaternion leftRot = Quaternion.Euler(0f, 0f, -35f);
    private readonly Quaternion leftRotReverse = Quaternion.Euler(0f, 0f, -135f);

    private void Awake()
    {
        Player player = GetComponentInParent<Player>();
        if (player != null)
        {
            playerSprite = player.GetComponent<SpriteRenderer>();
        }

        if (playerSprite == null && GameManager.Instance?.Player != null)
        {
            playerSprite = GameManager.Instance.Player.GetComponent<SpriteRenderer>();
        }
    }

    private void LateUpdate()
    {
        if (playerSprite == null)
        {
            return;
        }

        bool isReverse = playerSprite.flipX;

        if (isLeft)
        {
            transform.localRotation = isReverse ? leftRotReverse : leftRot;
            spriter.flipY = isReverse;
            spriter.sortingOrder = isReverse ? 4 : 6;
        }
        else
        {
            transform.localPosition = isReverse ? rightPosReverse : rightPos;
            spriter.flipX = isReverse;
            spriter.sortingOrder = isReverse ? 6 : 4;
        }
    }
}
