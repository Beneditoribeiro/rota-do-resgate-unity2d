using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManagerHUD : MonoBehaviour
{
    public static GameManagerHUD Instance;

    [Header("Estado do Jogo")]
    public int lives = 3;
    public int score = 0;
    public int collectibles = 0;

    [Header("HUD")]
    public Text livesText;
    public Text scoreText;
    public Text collectiblesText;
    public GameObject feedbackPanel;
    public Text feedbackText;

    [Header("Audio e Feedback")]
    public AudioSource sfxSource;
    public AudioClip collectClip;
    public AudioClip damageClip;
    public AudioSource musicSource;
    public AudioClip bgmClip;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (musicSource != null && bgmClip != null && !musicSource.isPlaying)
        {
            musicSource.clip = bgmClip;
            musicSource.loop = true;
            musicSource.Play();
        }
        UpdateHUD();
        if (feedbackPanel != null) feedbackPanel.SetActive(false);
    }

    public void AddCollectible(int points = 100, string message = "Item coletado!")
    {
        collectibles++;
        score += points;
        if (sfxSource != null && collectClip != null)
        {
            sfxSource.PlayOneShot(collectClip);
        }
        ShowFeedback(message);
        UpdateHUD();
    }

    public void TakeDamage(int damage = 1, string message = "Dano sofrido!")
    {
        lives -= damage;
        if (sfxSource != null && damageClip != null)
        {
            sfxSource.PlayOneShot(damageClip);
        }
        ShowFeedback(message);
        UpdateHUD();

        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void LoadNextLevel(string nextSceneName)
    {
        SceneManager.LoadScene(nextSceneName);
    }

    void ShowFeedback(string msg)
    {
        if (feedbackPanel != null && feedbackText != null)
        {
            feedbackText.text = msg;
            feedbackPanel.SetActive(true);
            CancelInvoke(nameof(HideFeedback));
            Invoke(nameof(HideFeedback), 1.2f);
        }
    }

    void HideFeedback()
    {
        if (feedbackPanel != null) feedbackPanel.SetActive(false);
    }

    void UpdateHUD()
    {
        if (livesText != null) livesText.text = "Vidas: " + lives;
        if (scoreText != null) scoreText.text = "Pontos: " + score;
        if (collectiblesText != null) collectiblesText.text = "Itens: " + collectibles;
    }
}
