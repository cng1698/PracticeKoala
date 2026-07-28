using UnityEngine;

public class GameModel : MonoBehaviour
{

    public static GameModel instance;

    private int score = 0;
    private bool isNewRecord = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public int getScore()
    {
        return score;
    }
    public void setScore(int points)
    {
        score = points;
    }

    public void ResetScore()
    {
        score = 0;
        isNewRecord = false;
    }
    public void updateScore()
    {
        int currentScore = PlayerPrefs.GetInt("Score", 0);
        if (score > currentScore)
        {
            isNewRecord = true;
            PlayerPrefs.SetInt("Score", score);
        }
    }

    public int getBestScore()
    {
        return PlayerPrefs.GetInt("Score", 0);
    }

    public bool getIsNewRecord()
    {
        return isNewRecord;
    }

    public void setSound(bool isOn)
    {
        PlayerPrefs.SetInt("Sound", isOn ? 1 : 0);
    }

    public bool getSound()
    {
        return PlayerPrefs.GetInt("Sound", 1) == 1;
    }
}
