using System;
using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    
    public static event Action clickPause;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    public void onClickPause()
    {
        SoundManager.instance.playSound(SoundManager.instance.BUTTON_CLICK_SOUND);
        clickPause?.Invoke();
    }

    public void setScoreNumber(int score)
    {
        scoreText.text = score.ToString();
    }
}
