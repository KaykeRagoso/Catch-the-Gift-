using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the game flow (menu, gameplay, game over), score and lives.
/// </summary>
public class GameManager : MonoBehaviour
{
    private enum State { Menu, Playing, GameOver }

    public static GameManager Instance { get; private set; }

    [Header("Game")]
    [SerializeField] private int lives = 3;
    [SerializeField] private int giftsPerExtraLife = 10;

    [Header("Screens")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Texts")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    [Header("Hearts")]
    [SerializeField] private Image[] heartImages;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    private const string BestScoreKey = "BestScore";

    // Static so it survives the scene reload and lets "Restart" skip the menu.
    private static bool skipMenu;

    private State state;
    private int score;
    private int giftsCaught;

    public bool IsPlaying => state == State.Playing;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
        SetState(skipMenu ? State.Playing : State.Menu);
        skipMenu = false;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (state == State.GameOver && keyboard.rKey.wasPressedThisFrame)
            Restart();
    }

    // UI button callbacks
    public void Play() => SetState(State.Playing);

    public void Restart()
    {
        skipMenu = true;
        Reload();
    }

    public void BackToMenu() => Reload();

    public void AddScore(int points)
    {
        if (!IsPlaying) return;

        score += points;
        giftsCaught++;

        // Reward every N catches, capped by the number of hearts on screen.
        if (giftsCaught % giftsPerExtraLife == 0 && lives < heartImages.Length)
            lives++;

        AudioManager.Instance.PlayCatch();
        UpdateUI();
    }

    public void LoseLife()
    {
        if (!IsPlaying) return;

        lives--;
        UpdateUI();

        if (lives <= 0) EndGame();
        else AudioManager.Instance.PlayHurt();
    }

    // Saves the best score locally and shows the results screen.
    private void EndGame()
    {
        int best = Mathf.Max(score, PlayerPrefs.GetInt(BestScoreKey, 0));
        PlayerPrefs.SetInt(BestScoreKey, best);
        PlayerPrefs.Save();

        finalScoreText.text = $"You caught {score} gifts!";
        bestScoreText.text = $"Best: {best}";
        AudioManager.Instance.PlayGameOver();
        SetState(State.GameOver);
    }

    // Single place that changes state, so panels and time scale stay in sync.
    private void SetState(State newState)
    {
        state = newState;
        menuPanel.SetActive(state == State.Menu);
        hudPanel.SetActive(state == State.Playing);
        gameOverPanel.SetActive(state == State.GameOver);
        Time.timeScale = state == State.Playing ? 1f : 0f;
    }

    private void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateUI()
    {
        scoreText.text = $"Gifts: {score}";
        livesText.text = $"Lives: {lives}";

        for (int i = 0; i < heartImages.Length; i++)
            heartImages[i].sprite = i < lives ? fullHeart : emptyHeart;
    }
}