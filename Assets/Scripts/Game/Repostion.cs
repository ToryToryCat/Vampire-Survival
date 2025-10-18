using UnityEngine;

public class Repostion : MonoBehaviour
{
    [SerializeField] private float tileSize = 40f;

    private Collider2D coll;

    private void Awake()
    {
        coll = GetComponent<Collider2D>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Area") || GameManager.Instance?.Player == null)
        {
            return;
        }

        Vector3 playerPos = GameManager.Instance.Player.transform.position;
        Vector3 myPos = transform.position;

        float diffX = Mathf.Abs(playerPos.x - myPos.x);
        float diffY = Mathf.Abs(playerPos.y - myPos.y);

        Vector3 playerDir = playerPos - myPos;

        float dirX = playerDir.x < 0 ? -1 : 1;
        float dirY = playerDir.y < 0 ? -1 : 1;

        switch (transform.tag)
        {
            case "Ground":
                if (diffX >= diffY)
                {
                    transform.Translate(Vector3.right * dirX * tileSize);
                }
                else
                {
                    transform.Translate(Vector3.up * dirY * tileSize);
                }

                break;

            case "Enemy":
                if (coll.enabled)
                {
                    Vector2 ranPos = new Vector2(Random.Range(-3f, 3f), Random.Range(-3f, 3f));
                    Vector2 input = GameManager.Instance.Player.InputVector;
                    transform.Translate((Vector3)(input * 20f + ranPos));
                }

                break;
        }
    }
}
