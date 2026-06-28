using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;

    public Animator Anim {  get { return anim; } }
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
}
