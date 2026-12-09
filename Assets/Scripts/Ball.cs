using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public GameObject lblMessage;
    public float speed = 8f;

    private Rigidbody2D rb;
    private Collider2D ballCollider;
    private Transform paddle;
    private Player player;
    private GameManager gameManager;
    private readonly List<Collider2D> ignoredBricks = new List<Collider2D>();
    private float moveSpeed;
    private bool isMoving;
    private bool isPiercing;
    private bool hasBeenLost;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ballCollider = GetComponent<Collider2D>();
        moveSpeed = Mathf.Clamp(speed, 6f, 12f);
    }

    public void Setup(Transform newPaddle, GameManager manager)
    {
        paddle = newPaddle;
        player = newPaddle.GetComponent<Player>();
        gameManager = manager;
        moveSpeed = Mathf.Clamp(speed, 6f, 12f);
        hasBeenLost = false;
        ResetBall();
    }

    void Update()
    {
        if (paddle == null || gameManager == null || gameManager.gameOver)
        {
            return;
        }

        if (!isMoving)
        {
            transform.position = paddle.position + new Vector3(0, 0.9f, 0);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Launch(new Vector2(Random.Range(-0.15f, 0.15f), 1f));
                ShowMessage("");
            }
        }
    }

    void FixedUpdate()
    {
        if (!isMoving)
        {
            return;
        }

        Vector2 velocity = rb.linearVelocity;
        if (velocity.sqrMagnitude < 0.01f)
        {
            return;
        }

        velocity = velocity.normalized * moveSpeed;
        if (Mathf.Abs(velocity.y) < moveSpeed * 0.35f)
        {
            float verticalDirection = velocity.y == 0f ? 1f : Mathf.Sign(velocity.y);
            velocity.y = verticalDirection * moveSpeed * 0.35f;
            velocity.x = Mathf.Sign(velocity.x) *
                         Mathf.Sqrt(moveSpeed * moveSpeed - velocity.y * velocity.y);
        }

        rb.linearVelocity = velocity;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Player>() != null)
        {
            float paddleWidth = other.collider.bounds.size.x;
            float hitPoint = (transform.position.x - other.transform.position.x) / (paddleWidth / 2f);
            float movementInfluence = player != null && player.speed > 0f
                ? player.MovementVelocity.x / player.speed * 0.18f
                : 0f;
            float horizontal = Mathf.Clamp(hitPoint * 0.75f + movementInfluence, -0.84f, 0.84f);
            rb.linearVelocity = new Vector2(horizontal, Mathf.Sqrt(1f - horizontal * horizontal)) * moveSpeed;
            gameManager.PlayBounceSound();
            return;
        }

        Brick brick = other.gameObject.GetComponent<Brick>();
        if (brick != null)
        {
            if (isPiercing && other.collider != null)
            {
                Physics2D.IgnoreCollision(ballCollider, other.collider, true);
                if (!ignoredBricks.Contains(other.collider))
                {
                    ignoredBricks.Add(other.collider);
                }
            }
        }
        else
        {
            gameManager.PlayBounceSound();
        }
    }

    public void Launch(Vector2 direction)
    {
        if (gameManager == null || gameManager.gameOver)
        {
            return;
        }

        isMoving = true;
        hasBeenLost = false;
        direction = direction.normalized;
        if (Mathf.Abs(direction.y) < 0.35f)
        {
            direction.y = Mathf.Sign(direction.y == 0f ? 1f : direction.y) * 0.35f;
            direction = direction.normalized;
        }
        rb.linearVelocity = direction * moveSpeed;
        ShowMessage("");
    }

    public void ResetBall()
    {
        isMoving = false;
        hasBeenLost = false;
        rb.linearVelocity = Vector2.zero;

        if (paddle != null)
        {
            transform.position = paddle.position + new Vector3(0, 0.9f, 0);
        }

        ShowMessage("Press Space to start\nMove with A/D or arrow keys");
    }

    public void StopBall()
    {
        isMoving = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void LostLife()
    {
        if (hasBeenLost || gameManager == null)
        {
            return;
        }

        hasBeenLost = true;
        StopBall();
        gameManager.BallLost(this);
    }

    public void SetPiercing(bool value)
    {
        isPiercing = value;
        if (!value)
        {
            foreach (Collider2D brickCollider in ignoredBricks)
            {
                if (brickCollider != null && ballCollider != null)
                {
                    Physics2D.IgnoreCollision(ballCollider, brickCollider, false);
                }
            }
            ignoredBricks.Clear();
        }
    }

    private void ShowMessage(string message)
    {
        if (lblMessage == null)
        {
            return;
        }

        TMP_Text text = lblMessage.GetComponent<TMP_Text>();
        if (text != null)
        {
            text.text = message;
        }

        lblMessage.SetActive(message != "");
    }
}
