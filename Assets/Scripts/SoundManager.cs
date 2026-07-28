using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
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

    public void playMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void playSound(AudioClip clip)
    {
        soundSource.PlayOneShot(clip);
    }

    public void UpdateSoundSettings()
    {
        bool isSoundOn = gameModel.getSound();
        musicSource.mute = !isSoundOn;
        soundSource.mute = !isSoundOn;
    }
}
