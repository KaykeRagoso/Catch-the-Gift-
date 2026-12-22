using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private enum State { Menu, Playing, GameOver }

    public static GameManager Instance { get; private set; }

    [Header("Jogo")]
    [SerializeField] private int lives = 3;

    [Header("Telas")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Textos")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    private const string BestKey = "BestScore";
    private static bool skipMenu;

    private State state;
    private int score;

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
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (state == State.GameOver && k.rKey.wasPressedThisFrame)
            Restart();
    }

    // Botões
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
        UpdateUI();
    }

    public void LoseLife()
    {
        if (!IsPlaying) return;
        lives--;
        UpdateUI();
        if (lives <= 0) EndGame();
    }

    private void EndGame()
    {
        int best = Mathf.Max(score, PlayerPrefs.GetInt(BestKey, 0));
        PlayerPrefs.SetInt(BestKey, best);
        PlayerPrefs.Save();

        finalScoreText.text = $"Você pegou {score} presentes!";
        bestScoreText.text = $"Recorde: {best}";
        SetState(State.GameOver);
    }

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
        scoreText.text = $"Presentes: {score}";
        livesText.text = $"Vidas: {lives}";
    }
}