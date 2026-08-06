using UnityEngine;

public class SoundManager : MonoBehaviour
{

    [Header("Music Clips")]
    public AudioClip LOBBY_MUSIC;
    public AudioClip GAME_MUSIC;
    public AudioClip RESULT_MUSIC;
    [Header("Sound Clips")]
    public AudioClip BUTTON_CLICK_SOUND;
    public AudioClip COUNTER_SOUND;
    public AudioClip CHANGE_DIRECTION_SOUND;
    public AudioClip GAME_OVER_SOUND;
    public AudioClip SCORE_UP_SOUND;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource soundSource;
    public static SoundManager instance;
    private GameModel gameModel;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        gameModel = GameModel.instance;
        if (gameModel == null)
        {
            Debug.LogError("GameModel instance not found!");
        }
        UpdateSoundSettings();
    }

    public void playMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null)
        {
            Debug.LogWarning("Attempted to play a null music clip.");
            return;
        }
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void playSound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("Attempted to play a null sound clip.");
            return;
        }
        soundSource.PlayOneShot(clip);
    }

    public void UpdateSoundSettings()
    {
        bool isSoundOn = gameModel.getSound();
        musicSource.mute = !isSoundOn;
        soundSource.mute = !isSoundOn;
    }
}
