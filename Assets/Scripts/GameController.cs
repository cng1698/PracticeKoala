using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class GameController : MonoBehaviour
{
    public Transition transition;
    public GameUI gameUI;
    public GameObject pauseNode;
    public DartManager dartManager;
    public Player player;
    public CountdownView countdownView;
    private bool isGameOver = false;
    private bool isPaused = false;
    
    void OnEnable()
    {
        Player.onPlayerHit += doGameOver;
        GameUI.clickPause += pauseGame;
        PauseView.clickResume += resumeGame;
        PauseView.clickBack += backToLobby;
        PauseView.clickReplay += replayGame;
        DartManager.onDartRemoved += addScore;
        CountdownView.onCountdownComplete += startGame;
    }

    void OnDisable()
    {
        Player.onPlayerHit -= doGameOver;
        GameUI.clickPause -= pauseGame;
        PauseView.clickResume -= resumeGame;
        PauseView.clickBack -= backToLobby;
        PauseView.clickReplay -= replayGame;
        DartManager.onDartRemoved -= addScore;
        CountdownView.onCountdownComplete -= startGame;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameModel.instance.ResetScore();
        SoundManager.instance.playMusic(SoundManager.instance.GAME_MUSIC, true);
        isGameOver = false;
        isPaused = true;
        player.isPause = true;
        dartManager.isPause = true;
        pauseNode.SetActive(false);
        playEnterTransition();
        gameUI.setScoreNumber(GameModel.instance.getScore());
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver || isPaused)
        {
            return;
        }
        if (Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            changePlayerDirection();
        }
        dartManager.playerCurrentPosition = player.transform.position;
    }
    private void playEnterTransition()
    {
        transition.playEnterTransition(() =>
        {
            countdownView.startCountdown();
        });
    }

    private void startGame()
    {
        isPaused = false;
        player.isPause = false;
        dartManager.isPause = false;
    }

    private void changePlayerDirection()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (player != null)
        {
            SoundManager.instance.playSound(SoundManager.instance.CHANGE_DIRECTION_SOUND);
            player.changeMoveDirection();
        }
    }

    private void addScore()
    {
        int currentScore = GameModel.instance.getScore();
        SoundManager.instance.playSound(SoundManager.instance.SCORE_UP_SOUND);
        currentScore++;
        GameModel.instance.setScore(currentScore);
        gameUI.setScoreNumber(currentScore);
        dartManager.updateDifficulty(currentScore);
    }
    private void doGameOver()
    {
        SoundManager.instance.playSound(SoundManager.instance.GAME_OVER_SOUND);
        isGameOver = true;
        player.isPause = true;
        dartManager.isPause = true;
        transition.playExitTransition(() => {}, "ResultScene");

    }
    // Pause the game and show the pause menu
    private void pauseGame()
    {
        isPaused = true;
        player.isPause = true;
        dartManager.isPause = true;
        pauseNode.SetActive(true);
        pauseNode.GetComponent<PauseView>().playEnterAnimation();
    }

    private void resumeGame()
    {
        isPaused = false;
        player.isPause = false;
        dartManager.isPause = false;
        pauseNode.SetActive(false);
    }

    private void backToLobby()
    {
        transition.playExitTransition(() =>
        {
            // Transition complete callback (if needed)
        }, "LobbyScene");
    }

    private void replayGame()
    {
        transition.playExitTransition(() =>
        {
            // Transition complete callback (if needed)
        }, "GameScene");
    }
}
