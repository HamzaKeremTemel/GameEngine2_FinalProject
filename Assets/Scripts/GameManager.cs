using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static bool skipMainMenu;

    public int remainingCargo = 5;
    public int minimumQuota = 3;
    public string nextLevel;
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
    public Button nextLevelButton, levelsButton, levelsBackButton;
    public Button[] levelButtons;
    public GameObject levelSelectPanel;
    public Slider masterVolumeSlider;

    public AudioSource bgmSource;
    public AudioClip winSound, loseSound, clickSound;

    bool isPaused;
    GameObject previousPanel;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        masterVolumeSlider.value = AudioListener.volume;
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);

        playButton.onClick.AddListener(StartGame);
        mainSettingsButton.onClick.AddListener(OpenSettingsFromMenu);
        mainExitButton.onClick.AddListener(QuitGame);
        resumeButton.onClick.AddListener(TogglePause);
        pauseSettingsButton.onClick.AddListener(OpenSettingsFromPause);
        pauseExitButton.onClick.AddListener(QuitGame);
        settingsBackButton.onClick.AddListener(CloseSettings);
        restartButton.onClick.AddListener(RestartGame);
        levelsButton.onClick.AddListener(OpenLevels);
        levelsBackButton.onClick.AddListener(CloseLevels);
        nextLevelButton.onClick.AddListener(NextOrLevels);

        levelButtons[0].onClick.AddListener(LoadLevel1);
        levelButtons[1].onClick.AddListener(LoadLevel2);
        levelButtons[2].onClick.AddListener(LoadLevel3);

        cargoStatusText.text = "CARGO: " + remainingCargo;

        if (skipMainMenu)
        {
            skipMainMenu = false;
            StartGame();
        }
        else
        {
            isGameActive = false;
            Time.timeScale = 0f;
            mainMenuPanel.SetActive(true);
            hudPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel.activeSelf) ClosePanel(settingsPanel);
            else if (levelSelectPanel.activeSelf) ClosePanel(levelSelectPanel);
            else if (isGameActive || isPaused) TogglePause();
        }
    }

    public void StartGame()
    {
        PlayClick();
        isGameActive = true;
        isPaused = false;
        Time.timeScale = 1f;
        mainMenuPanel.SetActive(false);
        hudPanel.SetActive(true);
    }

    public void TogglePause()
    {
        PlayClick();
        isPaused = !isPaused;
        isGameActive = !isPaused;
        if (isPaused) Time.timeScale = 0f;
        else Time.timeScale = 1f;
        pauseMenuPanel.SetActive(isPaused);
    }

    void OpenSettingsFromMenu()
    {
        OpenPanel(settingsPanel, mainMenuPanel);
    }

    void OpenSettingsFromPause()
    {
        OpenPanel(settingsPanel, pauseMenuPanel);
    }

    void CloseSettings()
    {
        ClosePanel(settingsPanel);
    }

    void OpenLevels()
    {
        OpenPanel(levelSelectPanel, mainMenuPanel);
    }

    void CloseLevels()
    {
        ClosePanel(levelSelectPanel);
    }

    void OpenPanel(GameObject panel, GameObject fromPanel)
    {
        PlayClick();
        previousPanel = fromPanel;
        fromPanel.SetActive(false);
        panel.SetActive(true);
    }

    void ClosePanel(GameObject panel)
    {
        PlayClick();
        panel.SetActive(false);
        previousPanel.SetActive(true);
    }

    void SetMasterVolume(float val)
    {
        AudioListener.volume = val;
    }

    void PlayClick()
    {
        bgmSource.PlayOneShot(clickSound, 0.7f);
    }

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
        Application.Quit();
    }

    public void OnCargoLost()
    {
        if (!isGameActive) return;
        remainingCargo--;
        cargoStatusText.text = "CARGO: " + remainingCargo;
        if (remainingCargo < minimumQuota) EndGame(false);
    }

    public void EndGame(bool isVictory)
    {
        isGameActive = false;
        endScreenPanel.SetActive(true);
        bool hasNext = isVictory && nextLevel != "";

        if (hasNext) endScreenTitleText.text = "LEVEL COMPLETE!";
        else if (isVictory) endScreenTitleText.text = "WIN!";
        else endScreenTitleText.text = "GAME OVER!";

        nextLevelButton.gameObject.SetActive(isVictory);
        Text buttonText = nextLevelButton.GetComponentInChildren<Text>();
        if (hasNext) buttonText.text = "NEXT LEVEL";
        else buttonText.text = "LEVELS";

        if (isVictory) bgmSource.PlayOneShot(winSound, 0.85f);
        else bgmSource.PlayOneShot(loseSound, 0.85f);
    }

    void NextOrLevels()
    {
        if (nextLevel == "") OpenPanel(levelSelectPanel, endScreenPanel);
        else LoadLevel(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void LoadLevel1()
    {
        LoadLevel(0);
    }

    void LoadLevel2()
    {
        LoadLevel(1);
    }

    void LoadLevel3()
    {
        LoadLevel(2);
    }

    void LoadLevel(int index)
    {
        PlayClick();
        skipMainMenu = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(index);
    }
}
