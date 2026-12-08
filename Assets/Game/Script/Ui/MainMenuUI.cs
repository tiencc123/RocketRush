using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using FMODUnity;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle soundToggle;

    [SerializeField] private string gameSceneName = "level1";

    private FMOD.Studio.Bus musicBus;
    private FMOD.Studio.Bus sfxBus;

    void Start()
    {
        musicBus = RuntimeManager.GetBus("bus:/Music");
        sfxBus = RuntimeManager.GetBus("bus:/SFX");

        // Đọc cài đặt đã lưu. Lần đầu mặc định bật âm.
        float music = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);
        bool soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);
        soundToggle.SetIsOnWithoutNotify(soundEnabled);

        musicBus.setVolume(music);
        sfxBus.setVolume(sfx);
        RuntimeManager.MuteAllEvents(!soundEnabled);

        // Tự nối sự kiện cho Slider và Toggle.
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        soundToggle.onValueChanged.AddListener(SetSoundEnabled);

        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        PlayerPrefs.Save();
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void SetMusicVolume(float value)
    {
        musicBus.setVolume(value);
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        sfxBus.setVolume(value);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void SetSoundEnabled(bool enabled)
    {
        // Toggle được tick = bật âm.
        // Keep FMOD's internal mute state in sync (also used by the Editor).
        RuntimeManager.MuteAllEvents(!enabled);
        PlayerPrefs.SetInt("SoundEnabled", enabled ? 1 : 0);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
