// GameManagerController.cs
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Device;

public class GameManagerController : Singleton<GameManagerController>
{
    public GameLogicController GameLogicControl { get; private set; }
    public SceneController SceneControl { get; private set; }
    public UIController UIControl { get; private set; }
    public VFXController VFXControl { get; private set; }
    public AudioController AudioControl { get; private set; }
    public LoadingSceneController LoadingSceneControl { get; private set; }
    public GameProgressController ProgressControl { get; private set; }
    public GameInputsController GameInputs { get; private set; }
    public CutsceneController CutsceneControl { get; private set; }

    [SerializeField] private List<SceneContainerEntry> sceneContainerEntries;

    [SerializeField] private List<SceneScreenEntry> sceneScreenEntries;

    private Dictionary<SceneType, ContainerType> sceneToContainer;

    private Dictionary<SceneType, ScreenType> sceneToScreen;

    protected override void Awake()
    {
        base.Awake();

        GameLogicControl = GetComponentInChildren<GameLogicController>();
        SceneControl = GetComponentInChildren<SceneController>();
        CutsceneControl = GetComponentInChildren<CutsceneController>();
        VFXControl = GetComponentInChildren<VFXController>();
        AudioControl = GetComponentInChildren<AudioController>();
        LoadingSceneControl = GetComponentInChildren<LoadingSceneController>();
        ProgressControl = GetComponentInChildren<GameProgressController>();
        GameInputs = GetComponent<GameInputsController>();
        UIControl = GetComponentInChildren<UIController>();





        sceneToContainer = new Dictionary<SceneType, ContainerType>();

        foreach (var entry in sceneContainerEntries)
        {
            sceneToContainer[entry.scene] = entry.container;
        }

        sceneToScreen = new Dictionary<SceneType, ScreenType>();

        foreach (var entry in sceneScreenEntries)
        {
            sceneToScreen[entry.scene] = entry.screen;
        }

        UIControl.OnHomeRequested += PlayHomeRequested;
        UIControl.OnLevel1Requested += PlayGameLevel1Requested;
        UIControl.OnLevel2Requested += PlayGameLevel2Requested;
        UIControl.OnLevel3Requested += PlayGameLevel3Requested;
        UIControl.OnLevelBossRequested += PlayGameLevelBossRequested;
        UIControl.OnRestartRequested += PlayRestartRequested;
        UIControl.OnPauseRequested += PlayPauseRequested;
        SceneControl.OnSceneLoaded += HandleSceneLoaded;
        GameLogicControl.OnScoreChanged += UIControl.UpdateScoreText;
        UIControl.OnSFXVolumeChanged += AudioControl.SetSfxVolume;
        UIControl.OnMusicVolumeChanged += AudioControl.SetMusicVolume;
        UIControl.SetSliderValuesWithoutNotify(AudioControl.GetSavedSfxVolume(), AudioControl.GetSavedMusicVolume());
    }

    private void Start()
    {
        AudioControl.PlayBGMusic(SceneType.HomeSceneFirst);

        UIControl.UpdateLevelButtons(ProgressControl.UnlockedCount);
    }

    private void OnDestroy()
    {
        UIControl.OnHomeRequested -= PlayHomeRequested;
        UIControl.OnLevel1Requested -= PlayGameLevel1Requested;
        UIControl.OnLevel2Requested -= PlayGameLevel2Requested;
        UIControl.OnLevel3Requested -= PlayGameLevel3Requested;
        UIControl.OnLevelBossRequested -= PlayGameLevelBossRequested;
        UIControl.OnRestartRequested -= PlayRestartRequested;
        UIControl.OnPauseRequested -= PlayPauseRequested;
        SceneControl.OnSceneLoaded -= HandleSceneLoaded;
        GameLogicControl.OnScoreChanged -= UIControl.UpdateScoreText;
        UIControl.OnSFXVolumeChanged += AudioControl.SetSfxVolume;
        UIControl.OnMusicVolumeChanged += AudioControl.SetMusicVolume;
    }

    private void Update()
    {
        if (GameInputs.GetButtonPause(SceneControl.IsGameplayScene()))
        {
            UIControl.TogglePause();
        }
    }

    private void PlayHomeRequested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneDirect(SceneType.HomeSceneFirst);
        });
    }

    private void PlayGameLevel1Requested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneWithLoading(SceneType.GameplaySceneThird);
        });
    }

    private void PlayGameLevel2Requested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneWithLoading(SceneType.GameplaySceneFourth);
        });
    }

    private void PlayGameLevel3Requested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneWithLoading(SceneType.GameplaySceneFifth);
        });
    }

    private void PlayGameLevelBossRequested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneWithLoading(SceneType.GameplaySceneBossFight);
        });
    }

    private void PlayRestartRequested()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.RestartCurrentScene();
        });
    }

    private void PlayPauseRequested(bool isPaused, bool resetSounds = false)
    {
        GameLogicControl.GamePause(isPaused);
        AudioControl.PauseAllSounds(isPaused, resetSounds);
    }

    public void PlayGameOverLose()
    {
        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneDirect(SceneType.GameOverSceneSixth);
        });
    }

    public void PlayGameOverWin()
    {
        ProgressControl.CompleteStage(SceneControl.CurrentScene);

        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneDirect(SceneType.GameOverSceneSeventh);
        });
    }

    public void PlayLevelCompleted()
    {
        ProgressControl.CompleteStage(SceneControl.CurrentScene);

        VFXControl.PlayFadeInFadeOut(() =>
        {
            SceneControl.LoadSceneDirect(SceneType.HomeSceneFirst);
        });
    }

    public void PlayCutScene(Transform _position)
    {
        CutsceneControl.InstantiateCutScene(_position);
    }

    private void HandleSceneLoaded(SceneType scene)
    {

        PlayPauseRequested(false, true);

        if (sceneToContainer.TryGetValue(scene, out var container))
        {
            UIControl.OpenContainer(container);
        }

        if (sceneToScreen.TryGetValue(scene, out var screen))
        {
            UIControl.OpenScreen(screen, trackHistory: false);
        }

        AudioControl.PlayBGMusic(scene);

        UIControl.UpdateLevelButtons(ProgressControl.UnlockedCount);

    }

    [Serializable]
    public class SceneContainerEntry
    {
        public SceneType scene;
        public ContainerType container;
    }

    [Serializable]
    public class SceneScreenEntry
    {
        public SceneType scene;
        public ScreenType screen;
    }
}