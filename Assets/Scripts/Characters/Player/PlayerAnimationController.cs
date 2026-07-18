using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private PlayerController playerController;
    private Animator anim;

    public Animator Anim {  get { return anim; } }
    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
        anim = GetComponent<Animator>();
    }

    //This method is called through the animation event.
    private void StateTriggerCalled()
    {    
        playerController.PlayerStates.stateMachine.StateTriggerCalled();
    }
}
