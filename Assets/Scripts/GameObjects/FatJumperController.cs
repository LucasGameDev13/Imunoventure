using UnityEngine;

public class FatJumperController : MonoBehaviour
{
    [SerializeField] private float bounceVelocity = 18f;

    private Collider2D bounceCollider;

    private void Awake()
    {
        bounceCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null || player.PlayerHealth.IsDead) return;

        if (other.bounds.center.y <= bounceCollider.bounds.center.y) return;

        if (!player.PlayerMovement.CanBounce) return;

        player.PlayerMovement.ApplyBounce(bounceVelocity);

        player.PlayerStates.stateMachine.OnChangeState(player.PlayerStates.PlayerJump);
    }
}
