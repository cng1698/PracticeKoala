using UnityEngine;
using System.Collections.Generic;
using System;

public class Player : MonoBehaviour
{
    public static event Action onPlayerHit;
    public Sprite playerDieSprite;
    public ParticleSystem hitEffect;
    public bool isPause = false;
    public TrailNode trailNode;
    public Sprite trailSprite;
    private Vector3 trailOffset = new Vector3(0, 0, 0);
    private Vector2 moveDirection;
    private const float MOVE_SPEED = 1.5f;
    private readonly Vector2 STOP_DIRECTION = new Vector2(0, 0);
    private readonly List<Vector2> MOVE_DIRECTIONS = new List<Vector2>
    {
        new Vector2(1, 1),
        new Vector2(1, -1),
        new Vector2(-1, -1),
        new Vector2(-1, 1)                   
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveDirection = MOVE_DIRECTIONS[0];
        StartCoroutine(trailNode.keepCreateTrail(transform, trailSprite, trailOffset));
    }

    void Update()
    {
        if (!isPause)
        {
            move();
        }
    }

    public void changeMoveDirection()
    {
        int currentIndex = MOVE_DIRECTIONS.IndexOf(moveDirection);
        int nextIndex = (currentIndex + 1) % MOVE_DIRECTIONS.Count;
        moveDirection = MOVE_DIRECTIONS[nextIndex];
    }

    private void move()
    {
        Vector2 moveDistance = moveDirection * MOVE_SPEED * Time.deltaTime;
        transform.Translate(moveDistance);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        doPlayerDie();
        onPlayerHit?.Invoke();
    }

    void doPlayerDie()
    {
        moveDirection = STOP_DIRECTION;
        hitEffect.Play();
        GetComponent<SpriteRenderer>().sprite = playerDieSprite;
        GetComponent<Collider2D>().enabled = false;
    }
}
