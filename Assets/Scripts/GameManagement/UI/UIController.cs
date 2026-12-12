using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ContainerType
{
    None,
    Home_Container,
    Loading_Container,
    GameLevel_Container,
    GameOverLose_Container,
    GameOverWin_Container,
}

public enum ScreenType
{
    None,
    Home_HUD,
    Configuration_HUD,
    Play_HUD,
    GameLevels_HUD,
    Loading_HUD,
    GamePlay_HUD,
    GameQuiz_HUD,
    Pause_HUD,
    GameOverWin_HUD,
    GameOverLose_HUD,
    GameControls_HUD,
    GameTeam_HUD
}

public class UIController : MonoBehaviour
{
    private List<IButton> allButtons;

    [Header("Screens and Containers Settings")]
    [SerializeField] private List<ContainerEntry> containerEntries;
    [SerializeField] private List<ScreenEntry> screenEntries;

    [Header("HUD Elements Settings")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Slider gameSFXVolumeSlider;
    [SerializeField] private Slider gameMusicVolumeSlider;

    private Dictionary<ContainerType, GameObject> containers;
    private Dictionary<ScreenType, GameObject> screens;

    private GameObject currentContainer;
    private ContainerType currentContainerType = ContainerType.None;

    private GameObject currentScreen;
    private ScreenType currentScreenType = ScreenType.None;

    private Stack<ScreenType> screenHistory = new Stack<ScreenType>();

    private List<ButtonController> buttonControllers;

    public event Action OnHomeRequested;
    public event Action OnPlayRequested;
    public event Action OnConfigurationRequested;
    public event Action OnExitRequested;
    public event Action OnPlayGameRequested;
    public event Action OnLevel1Requested;
    public event Action OnLevel2Requested;
    public event Action OnLevel3Requested;
    public event Action OnLevelBossRequested;
    public event Action OnRestartRequested;
    public event Action<bool, bool> OnPauseRequested;
    public event Action OnGameControlsRequested;
    public event Action OnGameTeamRequested;
    public event Action OnBackRequested;
    public event Action<float> OnSFXVolumeChanged;
    public event Action<float> OnMusicVolumeChanged;

    public bool IsPaused => currentScreenType == ScreenType.Pause_HUD;

    public bool developingProcessCheck;

    private void Awake()
    {
        buttonControllers = new List<ButtonController>(GetComponentsInChildren<ButtonController>(true));
        allButtons = new List<IButton>(buttonControllers);

        containers = new Dictionary<ContainerType, GameObject>();
        foreach (var entry in containerEntries)
        {
            containers[entry.type] = entry.container;
        }

        screens = new Dictionary<ScreenType, GameObject>();
        foreach (var entry in screenEntries)
        {
            screens[entry.type] = entry.screen;
        }
    }

    private void Start()
    {
        if (developingProcessCheck) { return; }

        UnregisterButtons();

        RegisterButtons();

        RegisterSliders();

        OpenContainer(ContainerType.Home_Container);

        OpenScreen(ScreenType.Home_HUD, trackHistory: false);
    }

    private void OnDestroy()
    {
        UnregisterButtons();
        UnregisterSliders();
    }

    private void RegisterSliders()
    {
        gameSFXVolumeSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        gameMusicVolumeSlider.onValueChanged.AddListener(OnMusicSliderChanged);
    }

    private void RegisterButtons()
    {
        foreach (var btn in allButtons)
        {
            switch (btn.Type)
            {
                case ButtonType.Home:
                    btn.AddListener(OnHomeClicked);
                    break;
                case ButtonType.Play:
                    btn.AddListener(OnPlayClicked);
                    break;
                case ButtonType.PlayGame:
                    btn.AddListener(OnPlayGameClicked);
                    break;
                case ButtonType.Controls:
                    btn.AddListener(OnGameControlsClicked);
                    break;
                case ButtonType.Team:
                    btn.AddListener(OnGameTeamClicked);
                    break;
                case ButtonType.Pause:
                    btn.AddListener(OnPauseClicked);
                    break;
                case ButtonType.Level_1:
                    btn.AddListener(OnLevel1Clicked);
                    break;
                case ButtonType.Level_2:
                    btn.AddListener(OnLevel2Clicked);
                    break;
                case ButtonType.Level_3:
                    btn.AddListener(OnLevel3Clicked);
                    break;
                case ButtonType.Level_Boss:
                    btn.AddListener(OnLevelBossClicked);
                    break;
                case ButtonType.Configuration:
                    btn.AddListener(OnConfigurationClicked);
                    break;
                case ButtonType.Restart:
                    btn.AddListener(OnRestartClicked);
                    break;
                case ButtonType.Back:
                    btn.AddListener(OnBackClicked);
                    break;
                case ButtonType.Exit:
                    btn.AddListener(OnExitClicked);
                    break;
            }
        }
    }

    private void UnregisterSliders()
    {
        gameSFXVolumeSlider.onValueChanged.RemoveListener(OnSFXSliderChanged);
        gameMusicVolumeSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);
    }

    private void UnregisterButtons()
    {
        foreach (var btn in allButtons)
        {
            switch (btn.Type)
            {
                case ButtonType.Home:
                    btn.RemoveListener(OnHomeClicked);
                    break;
                case ButtonType.Play:
                    btn.RemoveListener(OnPlayClicked);
                    break;
                case ButtonType.PlayGame:
                    btn.RemoveListener(OnPlayGameClicked);
                    break;
                case ButtonType.Controls:
                    btn.RemoveListener(OnGameControlsClicked);
                    break;
                case ButtonType.Team:
                    btn.RemoveListener(OnGameTeamClicked);
                    break;
                case ButtonType.Pause:
                    btn.RemoveListener(OnPauseClicked);
                    break;
                case ButtonType.Level_1:
                    btn.RemoveListener(OnLevel1Clicked);
                    break;
                case ButtonType.Level_2:
                    btn.RemoveListener(OnLevel2Clicked);
                    break;
                case ButtonType.Level_3:
                    btn.RemoveListener(OnLevel3Clicked);
                    break;
                case ButtonType.Level_Boss:
                    btn.RemoveListener(OnLevelBossClicked);
                    break;
                case ButtonType.Configuration:
                    btn.RemoveListener(OnConfigurationClicked);
                    break;
                case ButtonType.Restart:
                    btn.RemoveListener(OnRestartClicked);
                    break;
                case ButtonType.Back:
                    btn.RemoveListener(OnBackClicked);
                    break;
                case ButtonType.Exit:
                    btn.RemoveListener(OnExitClicked);
                    break;
            }
        }
    }

    private void OnHomeClicked()
    {
        OnHomeRequested?.Invoke();
    }

    private void OnPlayClicked()
    {
        OnPlayRequested?.Invoke();
        OpenScreen(ScreenType.Play_HUD);
    }
    private void OnPlayGameClicked()
    {
        OnPlayGameRequested?.Invoke();
        OpenScreen(ScreenType.GameLevels_HUD);
    }
    private void OnGameControlsClicked()
    {
        OnGameControlsRequested?.Invoke();
        OpenScreen(ScreenType.GameControls_HUD);
    }
    private void OnGameTeamClicked()
    {
        OnGameTeamRequested?.Invoke();
        OpenScreen(ScreenType.GameTeam_HUD);
    }
    private void OnLevel1Clicked()
    {
        OnLevel1Requested?.Invoke();
    }
    private void OnLevel2Clicked()
    {
        OnLevel2Requested?.Invoke();
    }
    private void OnLevel3Clicked()
    {
        OnLevel3Requested?.Invoke();
    }
    private void OnLevelBossClicked()
    {
        OnLevelBossRequested?.Invoke();
    }
    private void OnPauseClicked()
    {
        TogglePause();
    }
    private void OnConfigurationClicked()
    {
        OnConfigurationRequested?.Invoke();
        OpenScreen(ScreenType.Configuration_HUD);
    }
    private void OnRestartClicked()
    {
        OnRestartRequested?.Invoke();
    }
    private void OnBackClicked()
    {
        OnBackRequested?.Invoke();
        BackScreen();
    }
    private void OnExitClicked()
    {
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
    }

    public void OpenContainer(ContainerType type)
    {
        if (currentContainer != null) { currentContainer.SetActive(false); }

        if (containers.TryGetValue(type, out var container))
        {
            currentContainer = container;
            currentContainerType = type;
            container.SetActive(true);
        }
    }

    public void OpenScreen(ScreenType type, bool trackHistory = true)
    {
        if (currentScreen != null) { currentScreen.SetActive(false); }

        if (trackHistory && currentScreenType != ScreenType.None)
        {
            if (screenHistory.Count == 0 || screenHistory.Peek() != currentScreenType)
            {
                screenHistory.Push(currentScreenType);
            }
        }

        if (screens.TryGetValue(type, out var screen))
        {
            currentScreen = screen;
            currentScreenType = type;
            currentScreen.SetActive(true);
        }
    }
    private void BackScreen()
    {
        if (screenHistory.Count > 0)
        {
            bool wasPaused = currentScreenType == ScreenType.Pause_HUD;

            var previous = screenHistory.Pop();

            OpenScreen(previous, trackHistory: false);

            if (wasPaused)
            {
                OnPauseRequested?.Invoke(IsPaused, false);
            }
        }
        else
        {
            OpenScreen(ScreenType.Home_HUD, trackHistory: false);
        }
    }

    public void TogglePause()
    {
        if (currentScreenType == ScreenType.Pause_HUD)
        {
            BackScreen();
        }
        else
        {
            OpenScreen(ScreenType.Pause_HUD);
        }

        OnPauseRequested?.Invoke(IsPaused, false);
    }

    public void UpdateScoreText(int newScore)
    {
        scoreText.text = newScore.ToString();
    }

    private void OnSFXSliderChanged(float value)
    {
        OnSFXVolumeChanged?.Invoke(value);
    }

    private void OnMusicSliderChanged(float value)
    {
        OnMusicVolumeChanged?.Invoke(value);
    }

    public void SetSliderValuesWithoutNotify(float sfxValue, float musicValue)
    {
        gameSFXVolumeSlider.SetValueWithoutNotify(sfxValue);
        gameMusicVolumeSlider.SetValueWithoutNotify(musicValue);
    }

    public void UpdateLevelButtons(int unlockedCount)
    {
        foreach (var btn in buttonControllers)
        {
            int stageIndex = GetStageIndex(btn.Type);

            if (stageIndex < 0) continue;

            btn.SetInteractable(stageIndex < unlockedCount);
        }
    }

    private int GetStageIndex(ButtonType type)
    {
        switch (type)
        {
            case ButtonType.Level_1: return 0;
            case ButtonType.Level_2: return 1;
            case ButtonType.Level_3: return 2;
            case ButtonType.Level_Boss: return 3;
            default: return -1;
        }
    }

    [Serializable]
    public class ContainerEntry
    {
        public ContainerType type;
        public GameObject container;
    }

    [Serializable]
    public class ScreenEntry
    {
        public ScreenType type;
        public GameObject screen;
    }
}
