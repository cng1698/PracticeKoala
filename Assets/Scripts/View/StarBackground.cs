using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class StarBackground : MonoBehaviour
{
    public Sprite starSprite;
    private GameObject[] stars;
    private List<Sequence> sequences = new List<Sequence>();
    private const int STAR_COUNT = 10;
    private readonly Dictionary<string, float> X_RANGE = new Dictionary<string, float> { 
        ["MIN"] = -4.5f, 
        ["MAX"] = 4.5f
    };
    private readonly Dictionary<string, float> Y_RANGE = new Dictionary<string, float> { 
        ["MIN"] = -7f, 
        ["MAX"] = 7f
    };
    private readonly Dictionary<string, float> FADE_RANGE = new Dictionary<string, float> { 
        ["MIN"] = 0.5f, 
        ["MAX"] = 2f
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stars = new GameObject[STAR_COUNT];
        createStars();
    }

    private void playStarFadeAnimation(GameObject star)
    {
        SpriteRenderer starRenderer = star.GetComponent<SpriteRenderer>();
        float fadeDuration = Random.Range(FADE_RANGE["MIN"], FADE_RANGE["MAX"]);
        Tween fadeInAction = starRenderer.DOFade(1.0f, fadeDuration);
        Tween fadeOutAction = starRenderer.DOFade(0.0f, fadeDuration);
        Sequence sequence = DOTween.Sequence()
            .Append(fadeInAction)
            .Append(fadeOutAction)
            .OnComplete(() => playStarFadeAnimation(star));

        star.transform.localPosition = getRandomPosition();
        starRenderer.color = new Color(
            starRenderer.color.r,
            starRenderer.color.g,
            starRenderer.color.b,
            0.0f
        );
        sequences.Add(sequence);
    }

    private void createStars()
    {
        for (int index = 0; index < STAR_COUNT; index++)
        {
            GameObject star = new GameObject("Star" + index);
            SpriteRenderer renderer = star.AddComponent<SpriteRenderer>();
            renderer.sprite = starSprite;
            star.transform.localPosition = getRandomPosition();
            star.transform.SetParent(this.transform);
            stars[index] = star;
            playStarFadeAnimation(star);
        }
    }

    private Vector3 getRandomPosition()
    {
        Vector3 position = new Vector3(
            Random.Range(X_RANGE["MIN"], X_RANGE["MAX"]),
            Random.Range(Y_RANGE["MIN"], Y_RANGE["MAX"]),
            0f
        );
        return position;
    }

    private void OnDestroy()
    {
        foreach (var sequence in sequences)
        {
            sequence.Kill();
        }
    }
}
