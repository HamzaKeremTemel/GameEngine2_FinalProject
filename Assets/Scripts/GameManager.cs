using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static bool skipMainMenu;

    public int remainingCargo = 5;
    public int minimumQuota = 3;
    public bool isGameActive = false;

    public Text cargoStatusText;
    public GameObject hudPanel;
    public GameObject mainMenuPanel;
    public GameObject pauseMenuPanel;
    public GameObject settingsPanel;
    public GameObject endScreenPanel;
    public Text endScreenTitleText;

    public Button playButton, mainSettingsButton, mainExitButton;
    public Button resumeButton, pauseSettingsButton, pauseExitButton;
    public Button settingsBackButton, restartButton;
    public Slider masterVolumeSlider, musicVolumeSlider;
    public Toggle fullscreenToggle;

    public AudioSource bgmSource;
    public AudioClip winSound, loseSound, clickSound;

    bool isPaused;
    GameObject previousPanel;

    void Awake() => Instance = this;

    void Start()
    {
        float masterVol = PlayerPrefs.GetFloat("MasterVol", 1f);
        float musicVol = PlayerPrefs.GetFloat("MusicVol", 0.65f);
        AudioListener.volume = masterVol;
        if (bgmSource != null) bgmSource.volume = musicVol * 0.35f;

        if (masterVolumeSlider != null) { masterVolumeSlider.value = masterVol; masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume); }
        if (musicVolumeSlider != null) { musicVolumeSlider.value = musicVol; musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume); }
        if (fullscreenToggle != null) { fullscreenToggle.isOn = Screen.fullScreen; fullscreenToggle.onValueChanged.AddListener(v => Screen.fullScreen = v); }

        if (playButton != null) playButton.onClick.AddListener(StartGame);
        if (mainSettingsButton != null) mainSettingsButton.onClick.AddListener(() => OpenSettings(mainMenuPanel));
        if (mainExitButton != null) mainExitButton.onClick.AddListener(QuitGame);
        if (resumeButton != null) resumeButton.onClick.AddListener(TogglePause);
        if (pauseSettingsButton != null) pauseSettingsButton.onClick.AddListener(() => OpenSettings(pauseMenuPanel));
        if (pauseExitButton != null) pauseExitButton.onClick.AddListener(QuitGame);
        if (settingsBackButton != null) settingsBackButton.onClick.AddListener(CloseSettings);
        if (restartButton != null) restartButton.onClick.AddListener(RestartGame);

        if (endScreenPanel != null) endScreenPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (cargoStatusText != null) cargoStatusText.text = "CARGO: " + remainingCargo;

        if (skipMainMenu) { skipMainMenu = false; StartGame(); }
        else { isGameActive = false; Time.timeScale = 0f; if (mainMenuPanel != null) mainMenuPanel.SetActive(true); if (hudPanel != null) hudPanel.SetActive(false); }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel != null && settingsPanel.activeSelf) CloseSettings();
            else if (isGameActive || isPaused) TogglePause();
        }
        if (Input.GetKeyDown(KeyCode.R) && !isPaused && (isGameActive || (endScreenPanel != null && endScreenPanel.activeSelf)))
            RestartGame();
    }

    public void StartGame()
    {
        PlayClick();
        isGameActive = true;
        isPaused = false;
        Time.timeScale = 1f;
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
    }

    public void TogglePause()
    {
        PlayClick();
        isPaused = !isPaused;
        isGameActive = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(isPaused);
    }

    void OpenSettings(GameObject fromPanel)
    {
        PlayClick();
        previousPanel = fromPanel;
        if (fromPanel != null) fromPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    void CloseSettings()
    {
        PlayClick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (previousPanel != null) previousPanel.SetActive(true);
    }

    void SetMasterVolume(float val) { AudioListener.volume = val; PlayerPrefs.SetFloat("MasterVol", val); }
    void SetMusicVolume(float val) { if (bgmSource != null) bgmSource.volume = val * 0.35f; PlayerPrefs.SetFloat("MusicVol", val); }
    void PlayClick() { if (clickSound != null && bgmSource != null) bgmSource.PlayOneShot(clickSound, 0.7f); }

    public void RestartGame()
    {
        PlayClick();
        skipMainMenu = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        PlayClick();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnCargoLost()
    {
        if (!isGameActive) return;
        remainingCargo--;
        if (cargoStatusText != null) cargoStatusText.text = "CARGO: " + remainingCargo;
        if (remainingCargo < minimumQuota) EndGame(false);
    }

    public void EndGame(bool isVictory)
    {
        isGameActive = false;
        if (endScreenPanel != null) endScreenPanel.SetActive(true);
        if (endScreenTitleText != null) endScreenTitleText.text = isVictory ? "WIN!" : "GAME OVER!";
        AudioClip clip = isVictory ? winSound : loseSound;
        if (bgmSource != null && clip != null) bgmSource.PlayOneShot(clip, 0.85f);
    }
}
