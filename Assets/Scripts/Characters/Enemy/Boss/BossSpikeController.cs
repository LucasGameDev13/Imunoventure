using UnityEngine;

public class BossSpikeController : MonoBehaviour
{
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private GameObject explosionVFXPrefab;

    private void Start()
    {
        Invoke(nameof(Explode), lifeTime);
    }

    private void Explode()
    {
        if (explosionVFXPrefab != null)
        {
            Instantiate(explosionVFXPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}