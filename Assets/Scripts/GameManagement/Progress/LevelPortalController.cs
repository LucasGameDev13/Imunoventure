using UnityEngine;

public class LevelPortalController : EntityInteraction
{
    private bool isActivated;
    private PlayerController player;

    protected override void OnInteract()
    {
        if (isActivated) return;

        isActivated = true;

        player = FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            player.PlayerStates.stateMachine.OnChangeState(player.PlayerStates.PlayerIdleWin);
        }

        GameManagerController.Instance.PlayLevelCompleted();
    }

    protected override void OffInteract()
    {

    }
}
