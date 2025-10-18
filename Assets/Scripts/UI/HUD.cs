using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public enum InfoType { Exp, Level, Kill, Time, Health }

    [SerializeField] private InfoType type;

    private Text text;
    private Slider slider;
    private GameSession session;

    private void Awake()
    {
        text = GetComponent<Text>();
        slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        session = GameManager.Instance?.Session;

        if (session == null)
        {
            return;
        }

        switch (type)
        {
            case InfoType.Exp:
                session.ExperienceChanged += HandleExperienceChanged;
                HandleExperienceChanged(session.CurrentExp, session.CurrentExpTarget);
                break;
            case InfoType.Level:
                session.LevelChanged += HandleLevelChanged;
                HandleLevelChanged(session.Level);
                break;
            case InfoType.Kill:
                session.KillCountChanged += HandleKillChanged;
                HandleKillChanged(session.KillCount);
                break;
            case InfoType.Time:
                session.TimeChanged += HandleTimeChanged;
                HandleTimeChanged(session.ElapsedTime, session.MaxTime);
                break;
            case InfoType.Health:
                session.HealthChanged += HandleHealthChanged;
                HandleHealthChanged(session.Health, session.MaxHealth);
                break;
        }
    }

    private void Unsubscribe()
    {
        if (session == null)
        {
            return;
        }

        switch (type)
        {
            case InfoType.Exp:
                session.ExperienceChanged -= HandleExperienceChanged;
                break;
            case InfoType.Level:
                session.LevelChanged -= HandleLevelChanged;
                break;
            case InfoType.Kill:
                session.KillCountChanged -= HandleKillChanged;
                break;
            case InfoType.Time:
                session.TimeChanged -= HandleTimeChanged;
                break;
            case InfoType.Health:
                session.HealthChanged -= HandleHealthChanged;
                break;
        }

        session = null;
    }

    private void HandleExperienceChanged(int current, int required)
    {
        if (slider == null)
        {
            return;
        }

        slider.value = required <= 0 ? 1f : Mathf.Clamp01((float)current / required);
    }

    private void HandleLevelChanged(int level)
    {
        if (text == null)
        {
            return;
        }

        text.text = $"Lv.{level}";
    }

    private void HandleKillChanged(int killCount)
    {
        if (text == null)
        {
            return;
        }

        text.text = killCount.ToString();
    }

    private void HandleTimeChanged(float elapsed, float max)
    {
        if (text == null)
        {
            return;
        }

        float remainTime = Mathf.Max(0f, max - elapsed);
        int min = Mathf.FloorToInt(remainTime / 60f);
        int sec = Mathf.FloorToInt(remainTime % 60f);
        text.text = $"{min:D2}:{sec:D2}";
    }

    private void HandleHealthChanged(float health, float maxHealth)
    {
        if (slider == null)
        {
            return;
        }

        slider.value = maxHealth <= 0f ? 0f : Mathf.Clamp01(health / maxHealth);
    }
}
