using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingSceneController : MonoBehaviour
{
    public event Action OnLoadingSceneReady;

    public event Action<SceneType> OnSceneLoadCompleted;

    [SerializeField] private float sceneDelay;

    public void LoadScene(SceneType targetScene)
    {
        StartCoroutine(LoadSceneRoutine(targetScene));
    }

    private IEnumerator LoadSceneRoutine(SceneType targetScene)
    {
        yield return SceneManager.LoadSceneAsync(SceneType.LoadingSceneSecond.ToString());

        OnLoadingSceneReady?.Invoke();

        yield return new WaitForSeconds(sceneDelay);

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetScene.ToString());

        while (!operation.isDone)
        {
            yield return null;
        }


        OnSceneLoadCompleted?.Invoke(targetScene);
    }
}
