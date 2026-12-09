using UnityEngine;

public class Brick : MonoBehaviour
{
    public GameManager gameManager;

    private SpriteRenderer spriteRenderer;
    private int hitPoints;
    private int initialHitPoints;
    private bool destroyed;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(int durability, GameManager manager)
    {
        hitPoints = Mathf.Max(1, durability);
        initialHitPoints = hitPoints;
        gameManager = manager;
        destroyed = false;
        UpdateAppearance();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Ball ball = other.gameObject.GetComponent<Ball>();
        if (ball == null || gameManager == null || gameManager.gameOver || destroyed)
        {
            return;
        }

        hitPoints--;
        gameManager.BrickDamaged(this);
        if (hitPoints > 0)
        {
            UpdateAppearance();
            return;
        }

        destroyed = true;
        gameManager.BrickDestroyed(this, transform.position, spriteRenderer != null ? spriteRenderer.sprite : null);
        Destroy(gameObject);
    }

    private void UpdateAppearance()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (initialHitPoints <= 1)
        {
            spriteRenderer.color = new Color(1f, 0.58f, 0.18f);
        }
        else if (hitPoints == initialHitPoints)
        {
            spriteRenderer.color = new Color(0.25f, 0.68f, 1f);
        }
        else if (hitPoints > 1)
        {
            spriteRenderer.color = new Color(0.8f, 0.4f, 0.95f);
        }
        else
        {
            spriteRenderer.color = new Color(1f, 0.25f, 0.25f);
        }
    }
}
