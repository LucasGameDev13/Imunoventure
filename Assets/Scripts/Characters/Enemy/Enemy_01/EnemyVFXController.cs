using UnityEngine;

public class EnemyVFXController : EntityVFXController
{
    [Header("Enemy Death VFX")]
    [SerializeField] private GameObject deathVFXPrefab;

    public void PlayDeathVFX(Vector3 position)
    {
        Instantiate(deathVFXPrefab, position, Quaternion.identity);
    }
}
