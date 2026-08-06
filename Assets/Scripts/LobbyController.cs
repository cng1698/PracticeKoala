using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class LobbyController : MonoBehaviour
{
    public Image logo;
    public TextMeshProUGUI bestScoreText;
    public Button soundButton;
    public Sprite spriteSoundOn;
    public Sprite spriteSoundOff;
    public Transition transition;
    private List<Sequence> sequences = new List<Sequence>();
    // Logo animation parameters
    private const float ROTATE_DURATION = 0.5f;
    private const float ROTATE_ANGLE = 5f;
    private const float SCALE_DURATION = 0.5f;
    private const float SCALE_DELAY = 0.0f;
    private const float SCALE_AMOUNT = 1.2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bestScoreText.text = GameModel.instance.getBestScore().ToString();
        SoundManager.instance.playMusic(SoundManager.instance.LOBBY_MUSIC, true);
        playLogoAnimation();
        playEnterTransition();
        updateSoundButtonSprite();
    }

    public void OnClickStart()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        transition.playExitTransition(() =>
        {
            // Transition complete callback (if needed)
        }, "GameScene");
    }

    public void OnClickSoundButton()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        bool isSoundOn = GameModel.instance.getSound();
        GameModel.instance.setSound(!isSoundOn);
        SoundManager.instance.UpdateSoundSettings();
        updateSoundButtonSprite();
    }

    private void updateSoundButtonSprite()
    {
        bool isSoundOn = GameModel.instance.getSound();
        soundButton.image.sprite = isSoundOn ? spriteSoundOn : spriteSoundOff;
    }

    private void playEnterTransition()
    {
        transition.playEnterTransition(() =>
        {
            // Transition complete callback (if needed)
        });
    }

    private void playLogoAnimation()
    {
        Transform logoTransform = logo.transform;
        sequences.Add(DOTween.Sequence()
            .Append(logoTransform.DORotate(new Vector3(0, 0, ROTATE_ANGLE), ROTATE_DURATION).SetEase(Ease.InOutSine))
            .Append(logoTransform.DORotate(Vector3.zero, ROTATE_DURATION).SetEase(Ease.InOutSine))
            .Append(logoTransform.DORotate(new Vector3(0, 0, -ROTATE_ANGLE), ROTATE_DURATION).SetEase(Ease.InOutSine))
            .Append(logoTransform.DORotate(Vector3.zero, ROTATE_DURATION).SetEase(Ease.InOutSine))
            .SetLoops(-1, LoopType.Restart));
        sequences.Add(DOTween.Sequence()
            .AppendInterval(SCALE_DELAY)
            .Append(logoTransform.DOScale(SCALE_AMOUNT, SCALE_DURATION).SetEase(Ease.InOutSine))
            .Append(logoTransform.DOScale(1f, SCALE_DURATION).SetEase(Ease.InOutSine))
            .SetLoops(-1, LoopType.Restart));
    }

    private void OnDestroy()
    {
        foreach (var sequence in sequences)
        {
            sequence.Kill();
        }
        if (logo != null) DOTween.Kill(logo.transform);
    }
}
