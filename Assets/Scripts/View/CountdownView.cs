using UnityEngine;
using TMPro;
using System.Collections;
public class CountdownView : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public static event System.Action onCountdownComplete;
    private float countdownNumber;
    private const float COUNTDOWN_INTERVAL = 0.8f;
    private const float START_NUMBER = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdownNumber = START_NUMBER;
        countdownText.text = countdownNumber.ToString("0");
    }

    public void startCountdown()
    {
        countdownNumber = START_NUMBER;
        countdownText.text = countdownNumber.ToString("0");
        countdownText.gameObject.SetActive(true);
        StartCoroutine(doCountdown());
    }

    private IEnumerator doCountdown()
    {
        while (countdownNumber > 0)
        {
            SoundManager.instance.playSound(SoundManager.instance.COUNTER_SOUND);
            countdownText.text = countdownNumber.ToString("0");
            yield return new WaitForSeconds(COUNTDOWN_INTERVAL);
            countdownNumber--;
        }
        gameObject.SetActive(false);
        onCountdownComplete?.Invoke();
    }
}
