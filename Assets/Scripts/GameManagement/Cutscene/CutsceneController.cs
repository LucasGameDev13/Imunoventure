using UnityEngine;
using UnityEngine.Playables;

public class CutsceneController : MonoBehaviour
{
    private GameManagerController gameManagerController;

    [SerializeField] private GameObject endGameCutScene;

    private void Awake()
    {
        gameManagerController = GetComponentInParent<GameManagerController>();
    }

    public void InstantiateCutScene(Transform _position)
    {
        if (endGameCutScene == null) { return; }

        GameObject instance = Instantiate(endGameCutScene, _position.position, Quaternion.identity);

        if (instance.TryGetComponent<PlayableDirector>(out var director))
        {
            director.stopped += OnCutsceneEnded;
        }
    }

    private void OnCutsceneEnded(PlayableDirector director)
    {
        director.stopped -= OnCutsceneEnded;

        gameManagerController?.PlayGameOverWin();
    }

}
