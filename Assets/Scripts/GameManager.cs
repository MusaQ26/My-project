
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text coinText;
    public Slider healthBar;
    public Text healthText;

    public GameObject winPanel;
    public GameObject gameOverPanel;

    public int totalCoins = 5;
    public int collectedCoins = 0;

    public int maxHealth = 100;
    public int currentHealth;

    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;

        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        UpdateCoinUI();
        UpdateHealthUI();
    }

    public void CollectCoin()
    {
        if (gameEnded) return;

        collectedCoins++;

        UpdateCoinUI();

        Debug.Log("Coin Collected!");
        
        if (collectedCoins >= totalCoins)
        {
            Debug.Log("All Coins Collected! Find the Exit!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded) return;

        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void UpdateCoinUI()
    {
        coinText.text = "Coins: " + collectedCoins + "/" + totalCoins;
    }

    void UpdateHealthUI()
    {
        healthBar.value = currentHealth;
        healthText.text = "Health: " + currentHealth;
    }

   public void WinGame()
{
    if (gameEnded) return;

    gameEnded = true;

    winPanel.SetActive(true);

    Time.timeScale = 0f;

    Debug.Log("YOU WIN!");
}

    public void GameOver()
{
    if (gameEnded) return;

    gameEnded = true;

    gameOverPanel.SetActive(true);

    Time.timeScale = 0f;

    Debug.Log("GAME OVER!");
}
   public void RestartGame()
{
    Time.timeScale = 1f;

    SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
    );
}
}
