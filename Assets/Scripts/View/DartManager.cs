using UnityEngine;
using System.Collections.Generic;

public class DartManager : MonoBehaviour
{
    public GameObject dartPrefab;
    public bool isPause = false;
    public Vector3 playerCurrentPosition;
    public static System.Action onDartRemoved;
    private float spawnTimer = 0f;
    private float spawnInterval = 0f;
    private int currentDifficultyLevel = 0;
    private List<GameObject> dartPool = new List<GameObject>();
    private readonly int[] DIFFICULTY = { 0, 10, 20, 30, 40 };
    private readonly (float min, float max)[] SPAWN_INTERVAL_RANGE = {
        (2.0f, 4.0f), // Difficulty level 0
        (1.5f, 3.0f), // Difficulty level 1
        (1.0f, 2.0f), // Difficulty level 2
        (0.8f, 1.5f), // Difficulty level 3
        (0.6f, 1.2f)  // Difficulty level 4
    };
    private readonly (float min, float max)[] DART_SPEED_RANGE = {
        (2.0f, 4.0f), // Difficulty level 0
        (3.0f, 5.0f), // Difficulty level 1
        (4.0f, 6.0f), // Difficulty level 2
        (5.0f, 7.0f), // Difficulty level 3
        (6.0f, 8.0f)  // Difficulty level 4
    };
    private readonly Dictionary<string, float> BOUNDS = new Dictionary<string, float>
    {
        ["LEFT"] = -6.0f,
        ["RIGHT"] = 6.0f,
        ["TOP"] = 3.7f,
        ["BOTTOM"] = -3.7f
    };
    private readonly (float min, float max) SPAWN_X_RANGE = (-6.0f, 6.0f);
    private readonly (float min, float max) SPAWN_Y_RANGE = (-3.7f, 3.7f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeSpawnInterval();
    }

    void Update()
    {
        if (!isPause)
        {
            spawnDart();
            moveDarts();
            checkDartOutOfBounds();
        }
    }

    public void updateDifficulty(int score)
    {
        for (int level = DIFFICULTY.Length - 1; level >= 0; level--)
        {
            if (score >= DIFFICULTY[level])
            {
                currentDifficultyLevel = level;
                break;
            }
        }
    }

    private void spawnDart()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            createDart();
            spawnTimer = 0f;
            changeSpawnInterval();
        }
    }
    private void moveDarts()
    {
        foreach (GameObject dart in dartPool)
        {
            if (dart != null)
            {
                Dart dartComponent = dart.GetComponent<Dart>();
                dartComponent.move();
                dartComponent.rotate();
            }
        }
    }
    private void changeSpawnInterval()
    {
        var range = SPAWN_INTERVAL_RANGE[currentDifficultyLevel];
        spawnInterval = Random.Range(range.min, range.max);
    }

    private void checkDartOutOfBounds()
    {
        for (int index = dartPool.Count - 1; index >= 0; index--)
        {
            GameObject dart = dartPool[index];
            if (dart != null)
            {
                Vector3 dartPosition = dart.transform.localPosition;
                if (dartPosition.x < BOUNDS["LEFT"] || dartPosition.x > BOUNDS["RIGHT"] ||
                    dartPosition.y < BOUNDS["BOTTOM"] || dartPosition.y > BOUNDS["TOP"])
                {
                    Destroy(dart);
                    dartPool.RemoveAt(index);
                    onDartRemoved?.Invoke();
                }
            }
        }
    }

    private void createDart()
    {
        Vector3 spawnPosition = getSpawnPosition();
        var speedRange = DART_SPEED_RANGE[currentDifficultyLevel];
        float dartSpeed = Random.Range(speedRange.min, speedRange.max);
        GameObject dart = Instantiate(dartPrefab);
        Dart dartComponent = dart.GetComponent<Dart>();

        dart.transform.SetParent(transform);
        dart.transform.localPosition = spawnPosition;
        dartComponent.speed = dartSpeed;
        dartComponent.setRandomSprite();
        dartComponent.updateMoveDirection(playerCurrentPosition);
        dartPool.Add(dart);
    }

    private Vector3 getSpawnPosition()
    {
        bool isHorizontalRandom = Random.value > 0.5f;
        float x, y;
        if (isHorizontalRandom)
        {
            x = Random.Range(SPAWN_X_RANGE.min, SPAWN_X_RANGE.max);
            y = Random.value > 0.5f ? SPAWN_Y_RANGE.min : SPAWN_Y_RANGE.max;
        }
        else
        {
            x = Random.value > 0.5f ? SPAWN_X_RANGE.min : SPAWN_X_RANGE.max;
            y = Random.Range(SPAWN_Y_RANGE.min, SPAWN_Y_RANGE.max);
        }
        return new Vector3(x, y, 0);
    }
}
