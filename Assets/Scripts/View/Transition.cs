using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class Transition : MonoBehaviour
{
    public Image fadeImage;
    private Color imageColor;
    private const float TRANSITION_DURATION = 0.5f;

    void Start()
    {
        imageColor = fadeImage.color;
    }
    
    public void playEnterTransition(System.Action onComplete)
    {
        DOTween.Kill(fadeImage);
        gameObject.SetActive(true);
        fadeImage.color = new Color(imageColor.r, imageColor.g, imageColor.b, 1);
        fadeImage.DOFade(0, TRANSITION_DURATION).OnComplete(() =>
        {
            gameObject.SetActive(false);
            onComplete?.Invoke();
        });
    }

    public void playExitTransition(System.Action onComplete, string nextSceneName)
    {
        DOTween.Kill(fadeImage);
        gameObject.SetActive(true);
        fadeImage.color = new Color(imageColor.r, imageColor.g, imageColor.b, 0);
        fadeImage.DOFade(1, TRANSITION_DURATION).OnComplete(() =>
        {
            onComplete?.Invoke();
            if (nextSceneName != "")
            {
                StartCoroutine(LoadSceneAsync(nextSceneName));
            }
        });
    }

    private void OnDisable()
    {
        if (fadeImage != null) DOTween.Kill(fadeImage);
    }

    private void OnDestroy()
    {
        if (fadeImage != null) DOTween.Kill(fadeImage);
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        var asyncOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        asyncOperation.allowSceneActivation = false;
        while (asyncOperation.progress < 0.9f)
        {
            yield return null;
        }
        asyncOperation.allowSceneActivation = true;
    }
}
