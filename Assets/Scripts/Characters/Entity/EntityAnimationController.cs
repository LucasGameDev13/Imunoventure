using UnityEngine;

public class EntityAnimationController : MonoBehaviour
{
    protected Animator anim;

    public Animator Anim { get { return anim; } }

    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
    }
}
