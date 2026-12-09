using TMPro;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum Type
    {
        Multiball,
        ExtraLife,
        ExpandedPaddle,
        PiercingBall
    }

    private static readonly Color[] Colors =
    {
        new Color(0.25f, 0.8f, 1f),
        new Color(0.4f, 1f, 0.4f),
        new Color(1f, 0.8f, 0.2f),
        new Color(1f, 0.35f, 0.55f)
    };

    private static readonly string[] Labels = { "M", "+", "P", "B" };

    private GameManager gameManager;
    private Rigidbody2D body;
    private Type type;
    private const float FallSpeed = 2.4f;

    public static void Spawn(Type type, Vector3 position, Sprite sprite, GameManager manager)
    {
        GameObject powerUpObject = new GameObject("PowerUp " + type);
        powerUpObject.transform.position = position;

        SpriteRenderer renderer = powerUpObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Colors[(int)type];
        renderer.sortingOrder = 5;

        CircleCollider2D trigger = powerUpObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.45f;

        Rigidbody2D body = powerUpObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;

        PowerUp powerUp = powerUpObject.AddComponent<PowerUp>();
        powerUp.type = type;
        powerUp.gameManager = manager;

        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(powerUpObject.transform, false);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = Labels[(int)type];
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = 0.35f;
        label.fontSize = 48;
        label.color = Color.white;
        label.GetComponent<MeshRenderer>().sortingOrder = 6;
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.linearVelocity = Vector2.down * FallSpeed;
    }

    void FixedUpdate()
    {
        if (body.position.y < -5.2f || Mathf.Abs(body.position.x) > 9f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() == null || gameManager == null)
        {
            return;
        }

        gameManager.ApplyPowerUp(type);
        Destroy(gameObject);
    }
}
