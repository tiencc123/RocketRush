using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using FMODUnity;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Mode")]
    [SerializeField] private bool isMainMenuScene = false;
    [SerializeField] private string firstLevelSceneName = "level1";
    [SerializeField] private string mainMenuSceneName = "mainmenu";
    [SerializeField] private int totalLevels = 15;

    [Header("Main Menu Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private Transform levelButtonsContainer;

    [Header("Gameplay Panels & HUD")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private Button pauseHudButton;
    [SerializeField] private Button nextLevelButton;

    [Header("HUD Displays")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highestScoreText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private Image fuelFillImage;
    [SerializeField] private TextMeshProUGUI fuelPercentText;

    [Header("Fuel Bar Visuals")]
    [SerializeField] private float fuelSmoothSpeed = 8f;
    [SerializeField] private Color fuelHighColor = new Color(0f, 0.90f, 1f, 1f);
    [SerializeField] private Color fuelMidColor = new Color(1f, 0.72f, 0.10f, 1f);
    [SerializeField] private Color fuelLowColor = new Color(1f, 0.22f, 0.18f, 1f);

    [Header("Settings Panel (Shared)")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle soundToggle;

    [Header("FMOD UI Audio")]
    public EventReference buttonClickEvent;

    private FMOD.Studio.Bus musicBus;
    private FMOD.Studio.Bus sfxBus;
    private bool fmodInitialized = false;

    private GameObject previousPanel;
    private bool isPaused = false;
    private bool isGameOver = false;

    private float targetFuelRatio = 1f;
    private float displayedFuelRatio = 1f;
    private bool fuelInitialized = false;

    private static bool portraitResolutionApplied = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        ApplyPortraitWindowOnStandalone();
    }

    private static void ApplyPortraitWindowOnStandalone()
    {
#if !UNITY_EDITOR && UNITY_STANDALONE
        if (portraitResolutionApplied) return;
        portraitResolutionApplied = true;
        int sysH = Display.main != null ? Display.main.systemHeight : 1080;
        int targetH = Mathf.Clamp(Mathf.RoundToInt(sysH * 0.88f), 640, 1280);
        int targetW = Mathf.RoundToInt(targetH * (9f / 16f));
        Screen.SetResolution(targetW, targetH, FullScreenMode.Windowed);
#endif
    }

    private void Start()
    {
        InitAudioSettings();
        InitPanels();
        BindLevelSelectButtons();
        BindAllButtonClickSounds();
    }

    private void Update()
    {
        UpdateFuelBarVisual();
        HandleEscapeKey();
    }

    private void InitAudioSettings()
    {
        try
        {
            musicBus = RuntimeManager.GetBus("bus:/Music");
            sfxBus = RuntimeManager.GetBus("bus:/SFX");
            fmodInitialized = true;
        }
        catch (Exception)
        {
            fmodInitialized = false;
        }

        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bool soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(music);
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (soundToggle != null)
        {
            soundToggle.SetIsOnWithoutNotify(soundEnabled);
            soundToggle.onValueChanged.RemoveListener(SetSoundEnabled);
            soundToggle.onValueChanged.AddListener(SetSoundEnabled);
        }

        ApplyAudioVolumes(music, sfx, soundEnabled);
    }

    private void ApplyAudioVolumes(float music, float sfx, bool soundEnabled)
    {
        if (fmodInitialized)
        {
            musicBus.setVolume(music);
            sfxBus.setVolume(sfx);
        }
        try
        {
            RuntimeManager.MuteAllEvents(!soundEnabled);
        }
        catch (Exception) { }
    }

    private void InitPanels()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (isMainMenuScene)
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
        }
        else
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
            if (pauseHudButton != null) pauseHudButton.gameObject.SetActive(true);
        }
    }

    private void BindLevelSelectButtons()
    {
        if (levelButtonsContainer == null) return;

        int childCount = levelButtonsContainer.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform child = levelButtonsContainer.GetChild(i);
            Button btn = child.GetComponent<Button>();
            if (btn == null) continue;

            int levelNum = i + 1;
            if (levelNum > totalLevels) break;

            // Only add runtime listener if no persistent OnClick is already wired in scene
            if (btn.onClick.GetPersistentEventCount() == 0)
            {
                int captured = levelNum;
                btn.onClick.AddListener(() => SelectLevel(captured));
            }
        }
    }

    private void HandleEscapeKey()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // If Settings is open, Esc acts like Back -> returns to previous panel
        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        if (isMainMenuScene)
        {
            if (levelSelectPanel != null && levelSelectPanel.activeSelf)
            {
                CloseLevelSelect();
            }
            return;
        }

        // Gameplay scene: Esc toggles Pause unless Win/Lose is already active
        if (!isGameOver)
        {
            TogglePause();
        }
    }

    private void UpdateFuelBarVisual()
    {
        if (fuelFillImage == null) return;

        if (!fuelInitialized)
        {
            displayedFuelRatio = targetFuelRatio;
        }
        else
        {
            displayedFuelRatio = Mathf.Lerp(displayedFuelRatio, targetFuelRatio, Time.unscaledDeltaTime * fuelSmoothSpeed);
            if (Mathf.Abs(displayedFuelRatio - targetFuelRatio) < 0.001f)
            {
                displayedFuelRatio = targetFuelRatio;
            }
        }

        fuelFillImage.fillAmount = displayedFuelRatio;

        // Color gradient: Cyan (>50%) -> Amber (25%-50%) -> Red (<25%) with low-fuel pulse
        Color barColor;
        if (displayedFuelRatio >= 0.5f)
        {
            float t = (displayedFuelRatio - 0.5f) / 0.5f;
            barColor = Color.Lerp(fuelMidColor, fuelHighColor, t);
        }
        else
        {
            float t = displayedFuelRatio / 0.5f;
            barColor = Color.Lerp(fuelLowColor, fuelMidColor, t);
        }

        if (displayedFuelRatio < 0.25f && !isPaused && !isGameOver)
        {
            float pulse = 0.72f + 0.28f * Mathf.Sin(Time.unscaledTime * 10f);
            barColor *= pulse;
            barColor.a = 1f;
        }

        fuelFillImage.color = barColor;
    }

    // ==================== HUD UPDATE API ====================

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void UpdateHighScore(int highScore)
    {
        if (highestScoreText != null)
            highestScoreText.text = "Best: " + highScore;
    }

    public void UpdateLives(int lives)
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    public void UpdateFuel(float currentFuel, float maxFuel)
    {
        float safeMax = Mathf.Max(0.01f, maxFuel);
        targetFuelRatio = Mathf.Clamp01(currentFuel / safeMax);

        if (!fuelInitialized)
        {
            displayedFuelRatio = targetFuelRatio;
            fuelInitialized = true;
            if (fuelFillImage != null)
                fuelFillImage.fillAmount = displayedFuelRatio;
        }

        if (fuelPercentText != null)
        {
            int pct = Mathf.RoundToInt(targetFuelRatio * 100f);
            fuelPercentText.text = "FUEL " + pct + "%";
        }
    }

    // ==================== MAIN MENU ACTIONS ====================

    public void PlayGame()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void OpenLevelSelect()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    public void CloseLevelSelect()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    public void SelectLevel(int levelIndex)
    {
        int clamped = Mathf.Clamp(levelIndex, 1, totalLevels);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene("level" + clamped);
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ==================== SETTINGS (CONTEXT-AWARE BACK) ====================

    public void OpenSettings()
    {
        previousPanel = DetectCurrentActivePanel();
        if (previousPanel != null) previousPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void OpenSettingsFrom(GameObject callerPanel)
    {
        previousPanel = callerPanel != null ? callerPanel : DetectCurrentActivePanel();
        if (previousPanel != null) previousPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        PlayerPrefs.Save();
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
            previousPanel = null;
        }
        else if (isMainMenuScene && mainPanel != null)
        {
            mainPanel.SetActive(true);
        }
        else if (!isMainMenuScene && !isGameOver && pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    private GameObject DetectCurrentActivePanel()
    {
        if (mainPanel != null && mainPanel.activeSelf) return mainPanel;
        if (levelSelectPanel != null && levelSelectPanel.activeSelf) return levelSelectPanel;
        if (pausePanel != null && pausePanel.activeSelf) return pausePanel;
        if (winPanel != null && winPanel.activeSelf) return winPanel;
        if (losePanel != null && losePanel.activeSelf) return losePanel;
        return null;
    }

    // ==================== AUDIO CALLBACKS ====================

    public void SetMusicVolume(float value)
    {
        if (fmodInitialized) musicBus.setVolume(value);
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        if (fmodInitialized) sfxBus.setVolume(value);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetSoundEnabled(bool enabled)
    {
        try
        {
            RuntimeManager.MuteAllEvents(!enabled);
        }
        catch (Exception) { }
        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);
    }

    private void BindAllButtonClickSounds()
    {
        Button[] allButtons = Resources.FindObjectsOfTypeAll<Button>();
        for (int i = 0; i < allButtons.Length; i++)
        {
            Button btn = allButtons[i];
            if (btn == null || btn.gameObject.scene != gameObject.scene) continue;
            btn.onClick.RemoveListener(PlayButtonClick);
            btn.onClick.AddListener(PlayButtonClick);
        }
    }

    public void PlayButtonClick()
    {
        if (buttonClickEvent.IsNull) return;
        RuntimeManager.PlayOneShot(buttonClickEvent);
    }

    // ==================== GAMEPLAY PAUSE / WIN / LOSE ====================

    public void TogglePause()
    {
        if (isMainMenuScene || isGameOver) return;
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        if (isMainMenuScene || isGameOver) return;
        isPaused = true;
        Time.timeScale = 0f;
        if (pauseHudButton != null) pauseHudButton.gameObject.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (isMainMenuScene || isGameOver) return;
        isPaused = false;
        Time.timeScale = 1f;
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseHudButton != null) pauseHudButton.gameObject.SetActive(true);
    }

    public void ShowWinScreen()
    {
        isGameOver = true;
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (pauseHudButton != null) pauseHudButton.gameObject.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);

        if (nextLevelButton != null)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            bool hasNext = nextIndex < SceneManager.sceneCountInBuildSettings;
            nextLevelButton.gameObject.SetActive(hasNext);
        }
    }

    public void ShowLoseScreen()
    {
        isGameOver = true;
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (pauseHudButton != null) pauseHudButton.gameObject.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);
    }

    public void RestartLevel()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void ReturnToMainMenu()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
