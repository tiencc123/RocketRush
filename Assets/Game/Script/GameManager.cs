using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 
using FMODUnity;
using Unity.VisualScripting;
public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highestScoreText;
    [SerializeField] private TextMeshProUGUI FuelAmountText;
    [SerializeField] private TextMeshProUGUI LivesText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Lander Rocket;
    [SerializeField] private FMODUnity.StudioEventEmitter bgMusic;
    public EventReference winSoundEvent;
    public EventReference loseSoundEvent;
    [SerializeField] private float GameOverDelay = 1f;
    [SerializeField] private ParticleSystem WinParticlePrefab;
    [SerializeField] private ParticleSystem LoseParticlePrefab;
    private bool isOver;
    
    public static GameManager Instance;
    private int score;
    private int highestScore;
    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        highestScore = PlayerPrefs.GetInt("Hi_Score", 0);
    }

    private void Start()
    {
        UpdateLives(3);
        UpdateScore(0);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHighScore(highestScore);
        }
        else if (highestScoreText != null)
        {
            highestScoreText.text = "Highest-Score: " + highestScore.ToString();
        }
    }

    public void UpdateScore(int amount)
    {
        score += amount;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(score);
        }
        else if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public void UpdateFuel(float amount)
    {
        UpdateFuel(amount, 45f);
    }

    public void UpdateFuel(float currentFuel, float maxFuel)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateFuel(currentFuel, maxFuel);
        }
        else if (FuelAmountText != null)
        {
            FuelAmountText.text = "Fuel: " + Mathf.CeilToInt(currentFuel).ToString();
        }
    }

    public void UpdateLives(int amount)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLives(amount);
        }
        else if (LivesText != null)
        {
            LivesText.text = "Lives: " + amount.ToString();
        }
    }

    private void UpdateHighestScore()
    {
        if (score > highestScore)
        {
            highestScore = score;
            PlayerPrefs.SetInt("Hi_Score", highestScore);
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateHighScore(highestScore);
            }
            else if (highestScoreText != null)
            {
                highestScoreText.text = "Highest_Score: " + highestScore.ToString();
            }
        }
    }
    public void GameWin()
    {
        if(isOver) return;
        isOver = true;
        UpdateHighestScore();
        ShowWin();
        GameOver();
        
        //Destroy(winParticle, 1f);
    }
    public void OnRestart()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RestartLevel();
            return;
        }
        Time.timeScale = 1f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }
    public void GameLose()
    {
        if(isOver) return;
        isOver = true;
        StartCoroutine(DelayGameOver());
    }
    public void GameOver()
    {
        if (UIManager.Instance == null && menuButton != null)
        {
            menuButton.gameObject.SetActive(true);
        }
        if (bgMusic != null)
        {
            bgMusic.Stop();
        }
        Time.timeScale = 0f;
    }
    private IEnumerator DelayGameOver()
    {
        yield return new WaitForSecondsRealtime(GameOverDelay);
        ShowLose();
        GameOver();
    }
    
    private void ShowWin()
    {
        if (WinParticlePrefab != null && CameraScript.Instance != null)
        {
            Vector3 spawnPosition = CameraScript.Instance.gameObject.transform.position;
            spawnPosition.z = 0f;
            ParticleSystem winParticle = Instantiate(WinParticlePrefab, spawnPosition, Quaternion.identity);
            winParticle.gameObject.SetActive(true);
        }
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowWinScreen();
        }
        else if (winPanel != null)
        {
            winPanel.gameObject.SetActive(true);
        }
        RuntimeManager.PlayOneShot(winSoundEvent, transform.position);
    }
    private void ShowLose()
    {
        if (LoseParticlePrefab != null && CameraScript.Instance != null)
        {
            Vector3 spawnPosition = CameraScript.Instance.gameObject.transform.position;
            spawnPosition.z = 0f;
            ParticleSystem loseParticle = Instantiate(LoseParticlePrefab, spawnPosition, Quaternion.identity);
            loseParticle.gameObject.SetActive(true);
        }
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowLoseScreen();
        }
        else
        {
            if (restartButton != null) restartButton.gameObject.SetActive(true);
            if (losePanel != null) losePanel.gameObject.SetActive(true);
        }
        RuntimeManager.PlayOneShot(loseSoundEvent, transform.position);
    }
    public void NextLevel()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.NextLevel();
            return;
        }
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("mainmenu");
        }
    }
    public void ChangeMenuScene()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ReturnToMainMenu();
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("mainmenu");
    }

}
