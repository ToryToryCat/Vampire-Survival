using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("# Game Object")]
    [SerializeField] private Player player;
    [SerializeField] private PoolManager pool;
    [SerializeField] private LevelUp uiLevelUp;
    [SerializeField] private GameResult uiResult;
    [SerializeField] private GameObject enemyCleaner;

    [Header("# Game Control")]
    [SerializeField] private float maxGameTime = 2 * 10f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int[] nextExp = { 10, 30, 60, 100, 150, 210, 280, 360, 450, 600 };

    private GameSession session;
    private Coroutine endRoutine;

    public Player Player => player;
    public PoolManager Pool => pool;
    public GameSession Session => session;
    public LevelUp LevelUpUI => uiLevelUp;
    public GameResult ResultUI => uiResult;
    public bool IsGameRunning => session != null && session.IsRunning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        session = new GameSession(maxGameTime, maxHealth, nextExp);
        RegisterSessionEvents();
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (session != null)
        {
            UnregisterSessionEvents();
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        session?.Tick(Time.deltaTime);
    }

    public void GameStart(int playerId)
    {
        session.Configure(maxGameTime, maxHealth, nextExp);
        session.StartSession(playerId, startingLevel);

        player.gameObject.SetActive(true);
        player.ConfigureForSession(playerId);

        if (uiResult != null)
        {
            uiResult.gameObject.SetActive(false);
            uiResult.ResetState();
        }

        if (enemyCleaner != null)
        {
            enemyCleaner.SetActive(false);
        }

        uiLevelUp?.Select(playerId);

        Resume();

        AudioManager.Instance?.PlayBgm(true);
        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Select);
    }

    public void GameRetry()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ApplyPlayerDamage(float amount)
    {
        session?.ApplyDamage(amount);
    }

    public void RestorePlayerHealth()
    {
        session?.RestoreHealth();
    }

    public void RegisterEnemyDefeat(int experienceReward)
    {
        session?.RegisterKill(experienceReward);
    }

    public void GrantExperience(int amount)
    {
        session?.GrantExperience(amount);
    }

    public void Stop()
    {
        session?.Pause();
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        session?.Resume();
        Time.timeScale = 1f;
    }

    private void RegisterSessionEvents()
    {
        if (session == null)
        {
            return;
        }

        session.VictoryAchieved += HandleVictory;
        session.DefeatOccurred += HandleDefeat;
        session.LevelUpReady += HandleLevelUpReady;
    }

    private void UnregisterSessionEvents()
    {
        session.VictoryAchieved -= HandleVictory;
        session.DefeatOccurred -= HandleDefeat;
        session.LevelUpReady -= HandleLevelUpReady;
    }

    private void HandleLevelUpReady()
    {
        uiLevelUp?.Show();
    }

    private void HandleVictory()
    {
        if (enemyCleaner != null)
        {
            enemyCleaner.SetActive(true);
        }

        if (endRoutine != null)
        {
            StopCoroutine(endRoutine);
        }

        endRoutine = StartCoroutine(GameVictoryRoutine());
    }

    private void HandleDefeat()
    {
        if (player != null)
        {
            player.HandleDeath();
        }

        if (endRoutine != null)
        {
            StopCoroutine(endRoutine);
        }

        endRoutine = StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        if (uiResult != null)
        {
            uiResult.gameObject.SetActive(true);
            uiResult.Lose();
        }

        Stop();

        AudioManager.Instance?.PlayBgm(false);
        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Lose);
    }

    private IEnumerator GameVictoryRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        if (uiResult != null)
        {
            uiResult.gameObject.SetActive(true);
            uiResult.Win();
        }

        Stop();

        AudioManager.Instance?.PlayBgm(false);
        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Win);
    }
}
