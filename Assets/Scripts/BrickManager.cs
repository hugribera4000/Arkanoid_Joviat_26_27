using System.Collections.Generic;
using UnityEngine;

public class BrickManager : MonoBehaviour
{
    public GameObject brickPrefab;

    [Min(1)] public int columns = 7;
    [Min(1)] public int rows = 3;
    [Min(0f)] public float spacing = 0.2f;

    private readonly List<GameObject> levelBricks = new List<GameObject>();

    public int LevelBrickCount
    {
        get { return levelBricks.Count; }
    }

    public void InitializeFromScene(Brick[] existingBricks)
    {
        if (existingBricks == null || existingBricks.Length == 0)
        {
            return;
        }

        brickPrefab = existingBricks[0].gameObject;
        foreach (Brick existingBrick in existingBricks)
        {
            if (existingBrick != null)
            {
                existingBrick.gameObject.SetActive(false);
            }
        }
    }

    public bool BuildLevel(int level, GameManager gameManager)
    {
        if (brickPrefab == null)
        {
            Debug.LogError("Cal assignar el prefab del brick al BrickManager.", this);
            return false;
        }

        SpriteRenderer prefabRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        if (prefabRenderer == null || prefabRenderer.sprite == null)
        {
            Debug.LogError("El prefab del brick ha de tenir un SpriteRenderer amb un sprite.", this);
            return false;
        }

        ClearLevel();
        columns = 8;
        rows = Mathf.Min(4 + level - 1, 6);

        Vector3 brickSize = Vector3.Scale(prefabRenderer.sprite.bounds.size, brickPrefab.transform.localScale);
        float stepX = Mathf.Abs(brickSize.x) + Mathf.Max(0f, spacing);
        float stepY = Mathf.Abs(brickSize.y) + Mathf.Max(0f, spacing);
        float startX = -(columns - 1) * stepX / 2f;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject brickObject = Instantiate(brickPrefab, transform);
                brickObject.transform.localPosition = new Vector3(startX + column * stepX, -row * stepY, 0f);
                brickObject.name = "Brick";
                brickObject.SetActive(true);

                Brick brick = brickObject.GetComponent<Brick>();
                if (brick == null)
                {
                    Debug.LogError("El prefab del brick ha de tenir un component Brick.", brickObject);
                    Destroy(brickObject);
                    continue;
                }

                float resistantRatio = Mathf.Min(0.15f + (level - 1) * 0.12f, 0.65f);
                int resistantInterval = Mathf.Max(2, Mathf.RoundToInt(1f / resistantRatio));
                bool isReinforced = (row * columns + column + level) % resistantInterval == 0;
                int durability = isReinforced
                    ? 2 + Mathf.Min((level - 1) / 3, 2)
                    : 1;
                brick.Initialize(durability, gameManager);
                levelBricks.Add(brickObject);
            }
        }

        return levelBricks.Count > 0;
    }

    public Sprite GetBrickSprite()
    {
        SpriteRenderer renderer = brickPrefab != null ? brickPrefab.GetComponent<SpriteRenderer>() : null;
        return renderer != null ? renderer.sprite : null;
    }

    public void ClearLevel()
    {
        foreach (GameObject brick in levelBricks)
        {
            if (brick != null)
            {
                brick.SetActive(false);
                Destroy(brick);
            }
        }
        levelBricks.Clear();
    }
}
