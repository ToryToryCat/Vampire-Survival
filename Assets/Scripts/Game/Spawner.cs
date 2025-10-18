using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private SpawnData[] spawnData;

    private float timer;
    private int currentLevel;

    private void Update()
    {
        if (!GameManager.Instance.IsGameRunning)
        {
            return;
        }

        timer += Time.deltaTime;

        float elapsedTime = GameManager.Instance.Session.ElapsedTime;
        currentLevel = Mathf.Min(Mathf.FloorToInt(elapsedTime / 10f), spawnData.Length - 1);

        float spawnInterval = spawnData[currentLevel].spawnTime > 0f
            ? spawnData[currentLevel].spawnTime
            : (currentLevel == 0 ? 0.5f : 0.3f);

        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }
    }

    private void Spawn()
    {
        GameObject enemy = GameManager.Instance.Pool.Get(0);
        enemy.transform.position = GetRandomPositionAround(GameManager.Instance.Player.transform);
        enemy.GetComponent<Enemy>().Init(spawnData[currentLevel]);
    }

    public Vector3 GetRandomPositionAround(Transform center, float offset = 10f)
    {
        float randomX = Random.Range(center.position.x - offset, center.position.x + offset);
        float randomY = Random.Range(center.position.y - offset, center.position.y + offset);
        float fixedZ = center.position.z;

        return new Vector3(randomX, randomY, fixedZ);
    }
}

[System.Serializable]
public class SpawnData
{
    public int spriteType;
    public int health;
    public float spawnTime;
    public float speed;
}
