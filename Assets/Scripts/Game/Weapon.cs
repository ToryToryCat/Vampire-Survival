using UnityEngine;

public class Weapon : MonoBehaviour
{
    private Player player;

    [SerializeField] private int id;
    [SerializeField] private int prefabId;
    [SerializeField] private float damage;
    [SerializeField] private int count;
    [SerializeField] private float baseSpeed;
    [SerializeField] private float speed;

    private float timer;

    public int Id => id;
    public float BaseSpeed => baseSpeed;
    public float Speed
    {
        get => speed;
        set => speed = value;
    }

    private void Awake()
    {
        player = GameManager.Instance.Player;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameRunning)
        {
            return;
        }

        if (id == 0)
        {
            transform.Rotate(Vector3.back * speed * Time.deltaTime);
            return;
        }

        timer += Time.deltaTime;

        if (timer > speed)
        {
            timer = 0f;
            Fire();
        }
    }

    public void LevelUp(float nextDamage, int nextCount)
    {
        damage = nextDamage;
        count = nextCount;

        if (id == 0)
        {
            Batch();
        }

        player.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
    }

    public void Init(ItemData data)
    {
        name = $"Weapon {data.itemId}";
        transform.SetParent(player.transform);
        transform.localPosition = Vector3.zero;

        id = data.itemId;
        damage = data.baseDamage;
        count = data.baseCount;
        baseSpeed = data.baseSpeed;

        PoolManager pool = GameManager.Instance.Pool;

        for (int i = 0; i < pool.prefabs.Length; i++)
        {
            if (data.projectile == pool.prefabs[i])
            {
                prefabId = i;
                break;
            }
        }

        int playerId = GameManager.Instance.Session?.PlayerId ?? 0;
        float speedMultiplier = Character.GetWeaponSpeedMultiplier(playerId);
        speed = baseSpeed * speedMultiplier;

        if (id == 0)
        {
            Batch();
        }

        Hand hand = player.Hands[(int)data.itemType];
        hand.spriter.sprite = data.hand;
        hand.gameObject.SetActive(true);

        player.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
    }

    private void Batch()
    {
        for (int i = 0; i < count; i++)
        {
            Transform bullet;

            if (i < transform.childCount)
            {
                bullet = transform.GetChild(i);
            }
            else
            {
                bullet = GameManager.Instance.Pool.Get(prefabId).transform;
                bullet.SetParent(transform);
            }

            bullet.localPosition = Vector3.zero;
            bullet.localRotation = Quaternion.identity;

            Vector3 rotationVector = (Vector3.forward * 360f * i) / count;
            bullet.Rotate(rotationVector);
            bullet.Translate(bullet.up * 1.5f, Space.World);
            bullet.GetComponent<Bullet>().Init(damage, -1, Vector3.zero);
        }
    }

    private void Fire()
    {
        Transform target = player.Scanner.nearestTarget;

        if (target == null)
        {
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        Transform bullet = GameManager.Instance.Pool.Get(prefabId).transform;
        bullet.position = transform.position;
        bullet.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        bullet.GetComponent<Bullet>().Init(damage, count, direction);

        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Range);
    }
}
