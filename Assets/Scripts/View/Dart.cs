using UnityEngine;

public class Dart : MonoBehaviour
{
    public Sprite[] dartSprites;
    public float speed;

    private Vector3 moveDirection;
    private const float ROTATION_SPEED = 360f; // Degrees per second
    private (float min, float max) SCALE_RANGE = (0.3f, 1f); // Range for dart speed
    private (float min, float max) AngleOffsetRange = (-30f, 30f); // Range for random angle offset in degrees
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float scale = Random.Range(SCALE_RANGE.min, SCALE_RANGE.max);
        transform.localScale = new Vector3(scale, scale, scale);
    }

    public void setRandomSprite()
    {
        int randomIndex = Random.Range(0, dartSprites.Length);
        GetComponent<SpriteRenderer>().sprite = dartSprites[randomIndex];
    }

    public void updateMoveDirection(Vector3 playerCurrentPosition)
    {
        Vector3 directionToPlayer = (playerCurrentPosition - transform.localPosition).normalized;
        // 目標向量先轉成角度計算偏差
        float directionAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        float randomAngleOffset = Random.Range(AngleOffsetRange.min, AngleOffsetRange.max);
        float finalAngle = directionAngle + randomAngleOffset;
        // 將最終角度轉回向量
        moveDirection = new Vector3(Mathf.Cos(finalAngle * Mathf.Deg2Rad), Mathf.Sin(finalAngle * Mathf.Deg2Rad), 0);
    }

    public void move()
    {
        float moveDistance = speed * Time.deltaTime;
        Vector3 moveVector = moveDirection.normalized * moveDistance;
        transform.localPosition += moveVector;
    }

    public void rotate()
    {
        float rotationAmount = ROTATION_SPEED * Time.deltaTime;
        transform.Rotate(0, 0, rotationAmount);
    }
}
