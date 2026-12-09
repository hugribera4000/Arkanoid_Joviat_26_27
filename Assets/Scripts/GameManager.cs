using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private enum GameState
    {
        Menu,
        Playing,
        LevelComplete,
        GameOver
    }

    private enum Sound
    {
        Bounce,
        BrickHit,
        BrickBreak,
        PowerUp,
        LifeLost
    }

    private const string BestScoreKey = "ArkanoidBestScore";
    private const float PowerUpDuration = 12f;
    private const float PowerUpDropChance = 0.25f;

    public bool gameOver = true;

    private Player player;
    private Ball ball;
    private BrickManager brickManager;
    private readonly HashSet<Ball> activeBalls = new HashSet<Ball>();
    private readonly List<AudioClip> soundClips = new List<AudioClip>();
    private AudioSource audioSource;
    private GameState state = GameState.Menu;
    private int score;
    private int lives = 3;
    private int level = 1;
    private int bricksRemaining;
    private int bestScore;
    private float widePaddleExpiresAt;
    private float piercingExpiresAt;

    void Start()
    {
        Time.timeScale = 1f;
        GameObject playerObject = GameObject.Find("Player");
        GameObject ballObject = GameObject.Find("Ball");
        brickManager = FindAnyObjectByType<BrickManager>();

        if (playerObject == null || ballObject == null)
        {
            Debug.LogError("La partida necessita un objecte Player i un objecte Ball a l'escena.");
            enabled = false;
            return;
        }

        player = playerObject.GetComponent<Player>();
        ball = ballObject.GetComponent<Ball>();

        if (player == null || ball == null)
        {
            Debug.LogError("Falta el component Player o Ball a l'escena.");
            enabled = false;
            return;
        }

        if (brickManager == null)
        {
            Brick[] existingBricks = FindObjectsByType<Brick>();
            if (existingBricks.Length == 0)
            {
                Debug.LogError("No s'ha trobat cap Brick ni cap BrickManager amb prefab a l'escena.");
                enabled = false;
                return;
            }

            GameObject managerObject = new GameObject("BrickManager");
            managerObject.transform.position = new Vector3(0f, 2.64f, 0f);
            brickManager = managerObject.AddComponent<BrickManager>();
            brickManager.InitializeFromScene(existingBricks);
        }

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            canvas.SetActive(false);
        }

        GameObject leftWallObject = GameObject.Find("Border Left");
        GameObject rightWallObject = GameObject.Find("Border Right");
        Collider2D leftWall = leftWallObject != null ? leftWallObject.GetComponent<Collider2D>() : null;
        Collider2D rightWall = rightWallObject != null ? rightWallObject.GetComponent<Collider2D>() : null;
        float leftLimit = leftWall != null ? leftWall.bounds.max.x + 0.05f : -9.5f;
        float rightLimit = rightWall != null ? rightWall.bounds.min.x - 0.05f : 9.3f;
        player.SetLimits(leftLimit, rightLimit);
        player.SetCanMove(false);
        ball.Setup(player.transform, this);
        ball.StopBall();
        SetGamePiecesVisible(false);
        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);

        SpriteRenderer paddleRenderer = player.GetComponent<SpriteRenderer>();
        if (paddleRenderer != null)
        {
            paddleRenderer.color = new Color(0.25f, 0.85f, 0.95f);
        }

        SpriteRenderer ballRenderer = ball.GetComponent<SpriteRenderer>();
        if (ballRenderer != null)
        {
            ballRenderer.color = new Color(1f, 0.92f, 0.55f);
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        CreateSoundClips();
    }

    void Update()
    {
        if (state == GameState.Playing)
        {
            if (widePaddleExpiresAt > 0f && Time.time >= widePaddleExpiresAt)
            {
                player.SetExpanded(false);
                widePaddleExpiresAt = 0f;
            }

            if (piercingExpiresAt > 0f && Time.time >= piercingExpiresAt)
            {
                piercingExpiresAt = 0f;
                foreach (Ball activeBall in activeBalls)
                {
                    if (activeBall != null)
                    {
                        activeBall.SetPiercing(false);
                    }
                }
            }
        }

        if (state == GameState.GameOver && Input.GetKeyDown(KeyCode.R))
        {
            ReturnToMenu();
        }
    }

    void OnGUI()
    {
        if (state == GameState.Playing)
        {
            Color previousHudColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.DrawTexture(new Rect(16f, 16f, Mathf.Min(700f, Screen.width - 32f), 48f), Texture2D.whiteTexture);
            GUI.color = previousHudColor;

            GUIStyle hudStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = Mathf.Clamp(Screen.height / 36, 16, 24),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            GUI.Label(new Rect(28f, 16f, Mathf.Min(680f, Screen.width - 56f), 48f),
                "Punts: " + score + "     Vides: " + lives + "     Nivell: " + level + "     Rècord: " + bestScore +
                "     Mou: A/D",
                hudStyle);
            return;
        }

        Color previousColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.78f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;

        float width = Mathf.Min(520f, Screen.width * 0.85f);
        float height = state == GameState.LevelComplete ? 280f : 320f;
        GUILayout.BeginArea(new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height));
        GUILayout.FlexibleSpace();

        if (state == GameState.Menu)
        {
            GUILayout.Label("ARKANOID", TitleStyle());
            GUILayout.Label("Millor puntuacio: " + bestScore, CenteredStyle());
            GUILayout.Space(20f);
            if (GUILayout.Button("Comencar partida", GUILayout.Height(48f)))
            {
                StartNewGame();
            }
        }
        else if (state == GameState.LevelComplete)
        {
            GUILayout.Label("NIVELL " + level + " COMPLETAT!", TitleStyle());
            GUILayout.Label("Puntuacio: " + score + "     Vides: " + lives, CenteredStyle());
            GUILayout.Space(20f);
            if (GUILayout.Button("Seguent nivell", GUILayout.Height(48f)))
            {
                StartNextLevel();
            }
        }
        else
        {
            GUILayout.Label("PARTIDA ACABADA", TitleStyle());
            GUILayout.Label("Puntuacio: " + score + "     Millor: " + bestScore, CenteredStyle());
            GUILayout.Space(20f);
            if (GUILayout.Button("Tornar al menu", GUILayout.Height(48f)))
            {
                ReturnToMenu();
            }
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndArea();
    }

    public void BrickDamaged(Brick brick)
    {
        if (state != GameState.Playing)
        {
            return;
        }

        AddScore(10 * level);
        PlaySound(Sound.BrickHit);
    }

    public void BrickDestroyed(Brick brick, Vector3 position, Sprite sprite)
    {
        if (state != GameState.Playing)
        {
            return;
        }

        AddScore(20 * level);
        bricksRemaining--;
        PlaySound(Sound.BrickBreak);

        if (Random.value < PowerUpDropChance)
        {
            PowerUp.Spawn((PowerUp.Type)Random.Range(0, 4), position, sprite, this);
        }

        if (bricksRemaining <= 0)
        {
            bricksRemaining = 0;
            state = GameState.LevelComplete;
            gameOver = true;
            player.SetCanMove(false);
            StopAllBalls();
        }
    }

    public void BallLost(Ball lostBall)
    {
        if (!activeBalls.Remove(lostBall))
        {
            return;
        }

        if (lostBall != ball)
        {
            Destroy(lostBall.gameObject);
        }
        else
        {
            lostBall.gameObject.SetActive(false);
        }

        if (activeBalls.Count > 0 || state != GameState.Playing)
        {
            return;
        }

        lives--;
        PlaySound(Sound.LifeLost);

        if (lives <= 0)
        {
            lives = 0;
            state = GameState.GameOver;
            gameOver = true;
            player.SetCanMove(false);
            SetGamePiecesVisible(false);
            return;
        }

        ball.gameObject.SetActive(true);
        ball.Setup(player.transform, this);
        if (IsPiercingActive())
        {
            ball.SetPiercing(true);
        }
        activeBalls.Add(ball);
        ball.Launch(new Vector2(Random.Range(-0.15f, 0.15f), 1f));
    }

    public void ApplyPowerUp(PowerUp.Type type)
    {
        if (state != GameState.Playing)
        {
            return;
        }

        PlaySound(Sound.PowerUp);
        switch (type)
        {
            case PowerUp.Type.Multiball:
                AddExtraBalls(2);
                break;
            case PowerUp.Type.ExtraLife:
                lives++;
                break;
            case PowerUp.Type.ExpandedPaddle:
                widePaddleExpiresAt = Time.time + PowerUpDuration;
                player.SetExpanded(true);
                break;
            case PowerUp.Type.PiercingBall:
                piercingExpiresAt = Time.time + PowerUpDuration;
                foreach (Ball activeBall in activeBalls)
                {
                    if (activeBall != null)
                    {
                        activeBall.SetPiercing(true);
                    }
                }
                break;
        }
    }

    public void PlayBounceSound()
    {
        PlaySound(Sound.Bounce);
    }

    public void PlayBrickSound()
    {
        PlaySound(Sound.BrickHit);
    }

    private void StartNewGame()
    {
        score = 0;
        lives = 3;
        level = 1;
        widePaddleExpiresAt = 0f;
        piercingExpiresAt = 0f;
        player.ResetPaddle();
        ball.gameObject.SetActive(true);
        CleanupBalls();
        ball.Setup(player.transform, this);
        if (!StartLevel())
        {
            state = GameState.Menu;
            gameOver = true;
            return;
        }

        state = GameState.Playing;
        gameOver = false;
        player.SetCanMove(true);
        SetGamePiecesVisible(true);
        ball.Launch(new Vector2(Random.Range(-0.15f, 0.15f), 1f));
    }

    private void StartNextLevel()
    {
        level++;
        CleanupBalls();
        ClearPowerUps();
        ball.gameObject.SetActive(true);
        ball.Setup(player.transform, this);
        if (!StartLevel())
        {
            state = GameState.GameOver;
            gameOver = true;
            return;
        }

        state = GameState.Playing;
        gameOver = false;
        player.SetCanMove(true);
        SetGamePiecesVisible(true);
        ball.Launch(new Vector2(Random.Range(-0.15f, 0.15f), 1f));
    }

    private bool StartLevel()
    {
        if (!brickManager.BuildLevel(level, this))
        {
            return false;
        }

        bricksRemaining = brickManager.LevelBrickCount;
        activeBalls.Add(ball);
        if (IsPiercingActive())
        {
            ball.SetPiercing(true);
        }
        return true;
    }

    private void ReturnToMenu()
    {
        state = GameState.Menu;
        gameOver = true;
        player.SetCanMove(false);
        player.ResetPaddle();
        CleanupBalls();
        ClearPowerUps();
        brickManager.ClearLevel();
        ball.gameObject.SetActive(true);
        ball.Setup(player.transform, this);
        widePaddleExpiresAt = 0f;
        piercingExpiresAt = 0f;
        SetGamePiecesVisible(false);
    }

    private void SetGamePiecesVisible(bool visible)
    {
        Renderer paddleRenderer = player != null ? player.GetComponent<Renderer>() : null;
        Renderer ballRenderer = ball != null ? ball.GetComponent<Renderer>() : null;
        if (paddleRenderer != null)
        {
            paddleRenderer.enabled = visible;
        }
        if (ballRenderer != null)
        {
            ballRenderer.enabled = visible;
        }
    }

    private void CleanupBalls()
    {
        foreach (Ball activeBall in activeBalls)
        {
            if (activeBall != null && activeBall != ball)
            {
                Destroy(activeBall.gameObject);
            }
        }
        activeBalls.Clear();
        ball.SetPiercing(false);
        ball.gameObject.SetActive(true);
    }

    private void StopAllBalls()
    {
        foreach (Ball activeBall in activeBalls)
        {
            if (activeBall != null)
            {
                activeBall.StopBall();
            }
        }
    }

    private void AddExtraBalls(int count)
    {
        Ball source = null;
        foreach (Ball activeBall in activeBalls)
        {
            if (activeBall != null)
            {
                source = activeBall;
                break;
            }
        }

        if (source == null)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject clone = Instantiate(source.gameObject, source.transform.position, Quaternion.identity);
            clone.name = "Ball";
            Ball extraBall = clone.GetComponent<Ball>();
            extraBall.Setup(player.transform, this);
            extraBall.transform.position = source.transform.position;
            extraBall.SetPiercing(IsPiercingActive());
            extraBall.Launch(new Vector2(i == 0 ? -0.65f : 0.65f, 0.76f));
            activeBalls.Add(extraBall);
        }
    }

    private void ClearPowerUps()
    {
        foreach (PowerUp powerUp in FindObjectsByType<PowerUp>())
        {
            powerUp.gameObject.SetActive(false);
            Destroy(powerUp.gameObject);
        }
    }

    private bool IsPiercingActive()
    {
        return piercingExpiresAt > Time.time;
    }

    private void AddScore(int amount)
    {
        score += amount;
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }
    }

    private GUIStyle TitleStyle()
    {
        return new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 14, 24, 48),
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
    }

    private GUIStyle CenteredStyle()
    {
        return new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 28, 16, 28),
            normal = { textColor = Color.white }
        };
    }

    private void CreateSoundClips()
    {
        int sampleRate = 22050;
        float[] frequencies = { 520f, 700f, 330f, 880f, 180f };
        for (int soundIndex = 0; soundIndex < frequencies.Length; soundIndex++)
        {
            const int sampleCount = 3308;
            AudioClip clip = AudioClip.Create("Arkanoid SFX " + soundIndex, sampleCount, 1, sampleRate, false);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = 1f - i / (float)sampleCount;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequencies[soundIndex] * t) * envelope * envelope * 0.35f;
            }
            clip.SetData(samples, 0);
            soundClips.Add(clip);
        }
    }

    private void PlaySound(Sound sound)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(soundClips[(int)sound], 0.2f);
        }
    }
}
