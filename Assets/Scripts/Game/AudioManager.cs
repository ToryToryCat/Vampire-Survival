using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("# BGM")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private float bgmVolume = 0.5f;

    [Header("# SFX")]
    [SerializeField] private AudioClip[] sfxClips;
    [SerializeField] private float sfxVolume = 0.7f;
    [SerializeField] private int channels = 8;

    private AudioSource bgmPlayer;
    private AudioHighPassFilter bgmEffect;
    private AudioSource[] sfxPlayers;
    private int channelIndex;

    public enum Sfx
    {
        Dead,
        Hit,
        LevelUp = 3,
        Lose,
        Melee,
        Range = 7,
        Select,
        Win
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Initialize();
    }

    private void Initialize()
    {
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.SetParent(transform);
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.loop = true;
        bgmPlayer.clip = bgmClip;

        if (Camera.main != null)
        {
            bgmEffect = Camera.main.GetComponent<AudioHighPassFilter>();
        }

        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.SetParent(transform);
        sfxPlayers = new AudioSource[channels];

        for (int i = 0; i < channels; i++)
        {
            sfxPlayers[i] = sfxObject.AddComponent<AudioSource>();
            sfxPlayers[i].playOnAwake = false;
            sfxPlayers[i].bypassListenerEffects = true;
            sfxPlayers[i].volume = sfxVolume;
        }
    }

    public void PlayBgm(bool play)
    {
        if (bgmPlayer == null)
        {
            return;
        }

        if (play)
        {
            if (!bgmPlayer.isPlaying)
            {
                bgmPlayer.Play();
            }
        }
        else
        {
            bgmPlayer.Stop();
        }
    }

    public void EffectBgm(bool enable)
    {
        if (bgmEffect == null)
        {
            return;
        }

        bgmEffect.enabled = enable;
    }

    public void PlaySfx(Sfx sfx)
    {
        if (sfxPlayers == null || sfxPlayers.Length == 0)
        {
            return;
        }

        for (int i = 0; i < channels; i++)
        {
            int loopIndex = (i + channelIndex) % channels;

            if (sfxPlayers[loopIndex].isPlaying)
            {
                continue;
            }

            int clipIndex = (int)sfx;

            if (sfx == Sfx.Hit || sfx == Sfx.Melee)
            {
                clipIndex += Random.Range(0, 2);
            }

            if (clipIndex >= 0 && clipIndex < sfxClips.Length)
            {
                channelIndex = loopIndex;
                sfxPlayers[channelIndex].clip = sfxClips[clipIndex];
                sfxPlayers[channelIndex].Play();
            }

            break;
        }
    }
}
