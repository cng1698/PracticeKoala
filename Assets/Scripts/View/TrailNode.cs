using UnityEngine;
using DG.Tweening;
using System.Collections;
public class TrailNode : MonoBehaviour
{
    struct TrailData
    {
        public Transform objectTransform;
        public Sprite TrailSprite;
    }
    private const float FADE_DURATION = 0.5f;
    private const float CREATE_INTERVAL = 0.1f;
    private const string TRAIL_SORTING_LAYER = "Trail"; // Ensure the trail is rendered behind the player

    void OnDestroy()
    {
        DOTween.KillAll();
        StopAllCoroutines();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public IEnumerator keepCreateTrail(Transform objectTransform, Sprite trailSprite, Vector3 offset)
    {
        while (true)
        {
            createTrail(objectTransform, trailSprite, offset);
            yield return new WaitForSeconds(CREATE_INTERVAL);
        }
    }

    private void createTrail(Transform objectTransform, Sprite trailSprite, Vector3 offset)
    {
        GameObject trailObject = new GameObject("Trail");
        trailObject.transform.SetParent(transform);
        trailObject.transform.position = objectTransform.position + offset;
        trailObject.transform.rotation = objectTransform.rotation;
        trailObject.transform.localScale = objectTransform.localScale;

        SpriteRenderer spriteRenderer = trailObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = trailSprite;
        spriteRenderer.sortingLayerName = TRAIL_SORTING_LAYER; // Ensure the trail is rendered behind the player

        spriteRenderer.DOFade(0f, FADE_DURATION).OnComplete(() =>
        {
            Destroy(trailObject);
        });
    }
}
