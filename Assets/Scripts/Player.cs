using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 14f;

    private float leftLimit = -9.5f;
    private float rightLimit = 9.3f;
    private Vector3 originalScale;
    private bool canMove;

    public Vector2 MovementVelocity { get; private set; }

    void Awake()
    {
        speed = Mathf.Max(speed, 14f);
        originalScale = transform.localScale;
    }

    public void SetLimits(float left, float right)
    {
        leftLimit = left;
        rightLimit = right;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
        MovementVelocity = Vector2.zero;
    }

    public void SetExpanded(bool expanded)
    {
        Vector3 scale = originalScale;
        scale.x *= expanded ? 1.5f : 1f;
        transform.localScale = scale;
    }

    public void ResetPaddle()
    {
        transform.localScale = originalScale;
        transform.position = new Vector3(0f, transform.position.y, transform.position.z);
        MovementVelocity = Vector2.zero;
    }

    void Update()
    {
        if (!canMove)
        {
            MovementVelocity = Vector2.zero;
            return;
        }

        float move = 0f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            move -= 1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            move += 1f;
        }

        Vector3 previousPosition = transform.position;
        Renderer playerRenderer = GetComponent<Renderer>();
        Collider2D playerCollider = GetComponent<Collider2D>();
        float halfWidth = playerRenderer != null ? playerRenderer.bounds.extents.x : 0f;
        if (playerCollider != null)
        {
            halfWidth = Mathf.Max(halfWidth, playerCollider.bounds.extents.x);
        }
        Vector3 position = previousPosition;
        position.x = Mathf.Clamp(position.x + move * speed * Time.deltaTime,
            leftLimit + halfWidth, rightLimit - halfWidth);
        transform.position = position;
        MovementVelocity = Time.deltaTime > 0f
            ? (position - previousPosition) / Time.deltaTime
            : Vector2.zero;
    }
}
