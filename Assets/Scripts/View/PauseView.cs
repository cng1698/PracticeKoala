using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System.Collections.Generic;

public class PauseView : MonoBehaviour
{
    public Button resumeButton;
    public Button backButton;
    public Button replayButton;
    public Button soundButton;
    public Sprite spriteSoundOn;
    public Sprite spriteSoundOff;
    public static event Action clickResume;
    public static event Action clickBack;
    public static event Action clickReplay;
    private const float ANIMATION_DURATION = 0.8f;
    private readonly Dictionary<string, (float left, float right, float top, float bottom)> START_OFFSET = new Dictionary<string, (float left, float right, float top, float bottom)>
    {
        ["RESUME"] = (1500, -1500, 0, 0),
        ["BACK"] = (-1500, 1500, 0, 0),
        ["REPLAY"] = (0, 0, 1500, -1500),
        ["SOUND"] = (0, 0, -1500, 1500)
    };
    private readonly Dictionary<string, (float left, float right, float top, float bottom)> END_OFFSET = new Dictionary<string, (float left, float right, float top, float bottom)>
    {
        ["RESUME"] = (0, 0, 0, 0),
        ["BACK"] = (0, 0, 0, 0),
        ["REPLAY"] = (0, 0, 0, 0),
        ["SOUND"] = (0, 0, 0, 0)
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateSoundButtonSprite();
    }

    public void playEnterAnimation()
    {
        playButtonAnimation(resumeButton, "RESUME");
        playButtonAnimation(backButton, "BACK");
        playButtonAnimation(replayButton, "REPLAY");
        playButtonAnimation(soundButton, "SOUND");
    }

    private void playButtonAnimation(Button button, string configKey)
    {
        RectTransform buttonRect = button.GetComponent<RectTransform>();
        Vector2 startMin = new Vector2(START_OFFSET[configKey].left, START_OFFSET[configKey].bottom);
        Vector2 startMax = new Vector2(-START_OFFSET[configKey].right, -START_OFFSET[configKey].top);
        Vector2 endMin = new Vector2(END_OFFSET[configKey].left, END_OFFSET[configKey].bottom);
        Vector2 endMax = new Vector2(-END_OFFSET[configKey].right, -END_OFFSET[configKey].top);

        buttonRect.offsetMin = startMin;
        buttonRect.offsetMax = startMax;
        DOTween.To(() => buttonRect.offsetMin, offset => buttonRect.offsetMin = offset, endMin, ANIMATION_DURATION);
        DOTween.To(() => buttonRect.offsetMax, offset => buttonRect.offsetMax = offset, endMax, ANIMATION_DURATION);
    }

    public void onClickResume()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        clickResume?.Invoke();
    }

    public void onClickBack()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        clickBack?.Invoke();
    }

    public void onClickReplay()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        clickReplay?.Invoke();
    }

    public void onClickSound()
    {
        bool isSoundOn = GameModel.instance.getSound();
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        GameModel.instance.setSound(!isSoundOn);
        SoundManager.instance.UpdateSoundSettings();
        updateSoundButtonSprite();
    }

    private void updateSoundButtonSprite()
    {
        bool isSoundOn = GameModel.instance.getSound();
        soundButton.image.sprite = isSoundOn ? spriteSoundOn : spriteSoundOff;
    }
}
