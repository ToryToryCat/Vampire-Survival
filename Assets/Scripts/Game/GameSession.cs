using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSession
{
    private readonly List<int> experienceThresholds = new List<int>();

    private bool isActive;
    private bool isPaused;
    private int playerId;
    private float elapsedTime;
    private float maxTime;
    private float health;
    private float maxHealth;
    private int level;
    private int killCount;
    private int currentExp;

    public event Action<GameSession> SessionStarted;
    public event Action<GameSession> SessionEnded;
    public event Action<bool> PauseStateChanged;
    public event Action<float, float> HealthChanged;
    public event Action<int, int> ExperienceChanged;
    public event Action<int> LevelChanged;
    public event Action<int> KillCountChanged;
    public event Action<float, float> TimeChanged;
    public event Action LevelUpReady;
    public event Action VictoryAchieved;
    public event Action DefeatOccurred;

    public GameSession(float maxTime, float maxHealth, IReadOnlyList<int> nextLevelExperience)
    {
        Configure(maxTime, maxHealth, nextLevelExperience);
    }

    public bool IsActive => isActive;
    public bool IsPaused => isPaused;
    public bool IsRunning => isActive && !isPaused;
    public int PlayerId => playerId;
    public float ElapsedTime => elapsedTime;
    public float MaxTime => maxTime;
    public float Health => health;
    public float MaxHealth => maxHealth;
    public int Level => level;
    public int KillCount => killCount;
    public int CurrentExp => currentExp;
    public int CurrentExpTarget => experienceThresholds.Count == 0
        ? 0
        : experienceThresholds[Mathf.Clamp(level - 1, 0, experienceThresholds.Count - 1)];

    public void Configure(float maxTime, float maxHealth, IReadOnlyList<int> nextLevelExperience)
    {
        this.maxTime = Mathf.Max(0f, maxTime);
        this.maxHealth = Mathf.Max(1f, maxHealth);

        experienceThresholds.Clear();

        if (nextLevelExperience != null)
        {
            foreach (int value in nextLevelExperience)
            {
                if (value > 0)
                {
                    experienceThresholds.Add(value);
                }
            }
        }
    }

    public void StartSession(int selectedPlayerId, int startingLevel = 1)
    {
        playerId = Mathf.Max(0, selectedPlayerId);
        elapsedTime = 0f;
        killCount = 0;
        isActive = true;
        isPaused = false;
        level = Mathf.Max(1, startingLevel);
        currentExp = 0;
        health = maxHealth;

        SessionStarted?.Invoke(this);
        TimeChanged?.Invoke(elapsedTime, maxTime);
        HealthChanged?.Invoke(health, maxHealth);
        ExperienceChanged?.Invoke(currentExp, CurrentExpTarget);
        LevelChanged?.Invoke(level);
        KillCountChanged?.Invoke(killCount);
    }

    public void Tick(float deltaTime)
    {
        if (!IsRunning)
        {
            return;
        }

        elapsedTime = Mathf.Min(elapsedTime + deltaTime, maxTime);
        TimeChanged?.Invoke(elapsedTime, maxTime);

        if (elapsedTime >= maxTime)
        {
            isActive = false;
            VictoryAchieved?.Invoke();
            SessionEnded?.Invoke(this);
        }
    }

    public void Pause()
    {
        if (!isActive || isPaused)
        {
            return;
        }

        isPaused = true;
        PauseStateChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (!isActive || !isPaused)
        {
            return;
        }

        isPaused = false;
        PauseStateChanged?.Invoke(false);
    }

    public bool ApplyDamage(float amount)
    {
        if (!IsRunning || amount <= 0f)
        {
            return false;
        }

        health = Mathf.Max(0f, health - amount);
        HealthChanged?.Invoke(health, maxHealth);

        if (health <= 0f)
        {
            isActive = false;
            DefeatOccurred?.Invoke();
            SessionEnded?.Invoke(this);
            return true;
        }

        return false;
    }

    public void RestoreHealth()
    {
        if (!isActive)
        {
            return;
        }

        health = maxHealth;
        HealthChanged?.Invoke(health, maxHealth);
    }

    public void RegisterKill(int experienceReward)
    {
        if (!isActive)
        {
            return;
        }

        killCount++;
        KillCountChanged?.Invoke(killCount);
        GrantExperience(experienceReward);
    }

    public void GrantExperience(int amount)
    {
        if (!isActive || amount <= 0)
        {
            return;
        }

        currentExp += amount;

        int required = CurrentExpTarget;

        while (required > 0 && currentExp >= required)
        {
            currentExp -= required;
            level++;
            LevelChanged?.Invoke(level);
            required = CurrentExpTarget;
            LevelUpReady?.Invoke();
        }

        ExperienceChanged?.Invoke(currentExp, required);
    }
}
