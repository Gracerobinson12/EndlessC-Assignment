using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public float gameDuration = 90f;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI statusText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip pickupClip;
    public AudioClip deliveryClip;

    float timeRemaining;
    int deliveryScore;
    bool gameActive = false;
    bool gameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        timeRemaining = gameDuration;
        deliveryScore = 0;
        gameActive = true;
        gameOver = false;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (musicSource != null) musicSource.Play();

        UpdateUI();
        SetStatus("Pick up a package!");
    }

    void Update()
    {
        if (!gameActive || gameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (timerText != null)
        {
            int secs = Mathf.CeilToInt(timeRemaining);
            timerText.text = "Time: " + secs.ToString();
            timerText.color = timeRemaining <= 15f ? Color.red : Color.white;
        }
        if (scoreText != null)
            scoreText.text = "Deliveries: " + deliveryScore.ToString();
    }

    public void OnPackagePickedUp()
    {
        if (!gameActive || gameOver) return;
        PlaySFX(pickupClip);
        SetStatus("Deliver the package!");
    }

    public void OnDeliveryComplete()
    {
        if (!gameActive || gameOver) return;
        deliveryScore++;
        PlaySFX(deliveryClip);
        SetStatus("Pick up a package!");
        UpdateUI();
        // Bonus time per delivery
        timeRemaining = Mathf.Min(timeRemaining + 5f, gameDuration);
    }

    public bool IsGameActive() => gameActive && !gameOver;

    void EndGame()
    {
        gameOver = true;
        gameActive = false;
        if (musicSource != null) musicSource.Stop();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Deliveries: " + deliveryScore;
        }
        SetStatus("");
    }

    public void SetStatus(string msg)
    {
        if (statusText != null)
            statusText.text = msg;
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }
}
