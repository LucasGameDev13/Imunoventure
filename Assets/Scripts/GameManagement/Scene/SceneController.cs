using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneType
{
    HomeSceneFirst,
    LoadingSceneSecond,
    GameplaySceneThird,
    GameplaySceneFourth,
    GameplaySceneFifth,
    GameOverSceneSixth,
    GameOverSceneSeventh,
    GameplaySceneBossFight
}

public class SceneController : MonoBehaviour
{
    [SerializeField] private LoadingSceneController loadingSceneControl;
    public event Action<SceneType> OnSceneLoaded;
    public SceneType CurrentScene { get; private set; }
    public SceneType LastGameplayScene { get; private set; }

    private void Awake()
    {
        loadingSceneControl.OnLoadingSceneReady += HandleLoadingSceneReady;
        loadingSceneControl.OnSceneLoadCompleted += HandleTargetSceneLoaded;
    }

    private void OnDestroy()
    {
        loadingSceneControl.OnLoadingSceneReady -= HandleLoadingSceneReady;
        loadingSceneControl.OnSceneLoadCompleted -= HandleTargetSceneLoaded;
    }

    public bool IsGameplayScene()
    {
        return IsGameplaySceneType(CurrentScene);
    }

    private bool IsGameplaySceneType(SceneType scene)
    {
        return scene == SceneType.GameplaySceneThird
        || scene == SceneType.GameplaySceneFourth
        || scene == SceneType.GameplaySceneFifth
        || scene == SceneType.GameplaySceneBossFight;
    }

    public void LoadSceneDirect(SceneType targetScene)
    {
        SceneManager.LoadScene(targetScene.ToString());

        CurrentScene = targetScene;

        if (IsGameplaySceneType(targetScene))
        {
            LastGameplayScene = targetScene;
        }

        OnSceneLoaded?.Invoke(targetScene);
    }

    public void LoadSceneWithLoading(SceneType targetScene)
    {
        loadingSceneControl.LoadScene(targetScene);
    }

    private void HandleLoadingSceneReady()
    {
        OnSceneLoaded?.Invoke(SceneType.LoadingSceneSecond);
    }

    private void HandleTargetSceneLoaded(SceneType targetScene)
    {
        CurrentScene = targetScene;

        if (IsGameplaySceneType(targetScene))
        {
            LastGameplayScene = targetScene;
        }

        OnSceneLoaded?.Invoke(targetScene);
    }

    public void RestartCurrentScene()
    {
        LoadSceneWithLoading(LastGameplayScene);
    }
}
