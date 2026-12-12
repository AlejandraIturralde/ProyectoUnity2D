using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;

    [Header("Victoria")]
    public GameObject winPanel;            // panel de "GANASTE"
    public TextMeshProUGUI winScoreText;   // texto del puntaje en el panel de victoria
    public AudioClip winSound;             // sonido de victoria (opcional)

    [Header("Vidas (corazones)")]
    public int maxLives = 3;
    public GameObject heartPrefab;         // el Prefab "Corazon" (UI Image)
    public Transform heartsContainer;      // el objeto "Corazones" del Canvas
    public Sprite fullHeart;               // corazon lleno
    public Sprite emptyHeart;              // corazon vacio (opcional)

    [Header("Sonido")]
    public AudioSource musicSource;

    private int score = 0;
    private int lives;
    private bool isGameOver = false;
    private List<Image> hearts = new List<Image>();

    private int totalCoins = 0;
    private int coinsCollected = 0;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);

        lives = maxLives;
        CrearCorazones();
        UpdateScoreText();
        UpdateHearts();
    }

    // ---------- MONEDAS Y VICTORIA ----------

    // Cada moneda se registra sola al empezar el juego
    public void RegisterCoin()
    {
        totalCoins++;
    }

    // Cada moneda avisa cuando la recogen
    public void CoinCollected()
    {
        coinsCollected++;
        if (coinsCollected >= totalCoins)
            Win();
    }

    public void Win()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (musicSource != null)
            musicSource.Stop();

        if (winSound != null)
            AudioSource.PlayClipAtPoint(winSound, Camera.main.transform.position);

        if (winScoreText != null)
            winScoreText.text = "Puntaje final: " + score;

        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    // ---------- PUNTAJE ----------

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Puntaje: " + score;
    }

    // ---------- VIDAS ----------

    void CrearCorazones()
    {
        if (heartPrefab == null || heartsContainer == null) return;

        // Borra los que hayan quedado puestos a mano
        foreach (Transform hijo in heartsContainer)
            Destroy(hijo.gameObject);

        // Crea un corazon por cada vida
        for (int i = 0; i < maxLives; i++)
        {
            GameObject h = Instantiate(heartPrefab, heartsContainer);
            hearts.Add(h.GetComponent<Image>());
        }
    }

    // Quita una vida. Devuelve true si todavia le quedan vidas.
    public bool LoseLife()
    {
        if (isGameOver) return false;

        lives--;
        UpdateHearts();

        if (lives <= 0)
        {
            GameOver();
            return false;
        }
        return true;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (hearts[i] == null) continue;

            if (emptyHeart != null)
            {
                hearts[i].sprite = (i < lives) ? fullHeart : emptyHeart;
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = (i < lives);
            }
        }
    }

    // ---------- FIN DEL JUEGO ----------

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (musicSource != null)
            musicSource.Stop();

        if (finalScoreText != null)
            finalScoreText.text = "Puntaje final: " + score;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
        void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }
}