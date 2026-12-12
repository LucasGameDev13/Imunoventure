using UnityEngine;

public class GameInputsController : MonoBehaviour
{
    private bool pauseButton;

    private GameInputsActions gameInputsActions;

    private void Awake()
    {
        gameInputsActions = new GameInputsActions();
    }

    private void OnEnable()
    {
        gameInputsActions.Enable();
    }

    private void OnDisable()
    {
        gameInputsActions.Disable();
    }

    public bool GetButtonPause(bool gamePlayScene)
    {
        if(gamePlayScene)
        {
            return pauseButton = gameInputsActions.GameManager.Pause.WasPressedThisFrame();
        }
        return false;
    }
}
