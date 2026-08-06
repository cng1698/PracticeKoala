using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class ResultController : MonoBehaviour
{
    public Transition transition;
    public Image resultPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public Button backButton;
    public Button replayButton;
    public Image newRecordImage;
    private const float ENTER_ANIMATION_DURATION = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameModel.instance.updateScore();
        SoundManager.instance.playMusic(SoundManager.instance.RESULT_MUSIC, true);
        initResultView();
        playEnterTransition();
    }

    public void onClickBackButton()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        transition.playExitTransition(() =>
        {
            // Transition complete callback (if needed)
        }, "LobbyScene");
    }

    public void onClickReplayButton()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        transition.playExitTransition(() =>
        {
            // Transition complete callback (if needed)
        }, "GameScene");
    }
    private void playEnterTransition()
    {
        transition.playEnterTransition(() =>
        {
            playEnterAnimation();
        });
    }

    private void initResultView()
    {
        resultPanel.color = new Color(
            resultPanel.color.r, resultPanel.color.g, resultPanel.color.b, 0
        );
        scoreText.color = new Color(
            scoreText.color.r, scoreText.color.g, scoreText.color.b, 0
        );
        scoreText.text = GameModel.instance.getScore().ToString();
        bestScoreText.color = new Color(
            bestScoreText.color.r, bestScoreText.color.g, bestScoreText.color.b, 0
        );
        bestScoreText.text = GameModel.instance.getBestScore().ToString();
        newRecordImage.color = new Color(
            newRecordImage.color.r, newRecordImage.color.g, newRecordImage.color.b, 0
        );
        newRecordImage.gameObject.SetActive(GameModel.instance.getIsNewRecord());
        backButton.enabled = false;
        backButton.image.color = new Color(
            backButton.image.color.r, backButton.image.color.g, backButton.image.color.b, 0
        );
        replayButton.enabled = false;
        replayButton.image.color = new Color(
            replayButton.image.color.r, replayButton.image.color.g, replayButton.image.color.b, 0
        );
    }

    private void playEnterAnimation()
    {
        resultPanel.DOFade(1, ENTER_ANIMATION_DURATION).OnComplete(() =>
        {
            scoreText.DOFade(1, ENTER_ANIMATION_DURATION);
            bestScoreText.DOFade(1, ENTER_ANIMATION_DURATION).OnComplete(() =>
            {
                newRecordImage.DOFade(1, ENTER_ANIMATION_DURATION);
                backButton.image.DOFade(1, ENTER_ANIMATION_DURATION).OnComplete(() =>
                {
                    backButton.enabled = true;
                });
                replayButton.image.DOFade(1, ENTER_ANIMATION_DURATION).OnComplete(() =>
                {
                    replayButton.enabled = true;
                });
            });
        });
    }
}
