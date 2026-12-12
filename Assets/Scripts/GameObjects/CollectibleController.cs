using UnityEngine;

public enum CollectibleType
{
    None,
    Health,
    Coin,
    Powerup
}

public class CollectibleController : MonoBehaviour, ICollectible
{

    [Header("Collectible Movement Settings")]

    [SerializeField] private float yOffset;

    [SerializeField] private float floatSpeed = 1f;

    private Vector3 startPosition;

    [Header("Collectible Settings")]

    [SerializeField] private Sprite[] collectibleSpriteRenderer;

    [SerializeField] private CollectibleType collectibleType;

    [SerializeField] private float collectibleValue;

    [SerializeField] private ParticleSystem collectibleEffect;

    private SpriteRenderer sr;

    public CollectibleType TypeCollectible => collectibleType;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if(collectibleSpriteRenderer.Length > 0 && sr != null)
        {
            sr.sprite = collectibleSpriteRenderer[Random.Range(0, collectibleSpriteRenderer.Length)];
        }

        startPosition = transform.position;

    }

    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * yOffset;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    public void Collect()
    {
        if (collectibleEffect != null)
        {
            ParticleSystem particle = Instantiate(collectibleEffect, transform.position,Quaternion.identity);

            particle.transform.SetParent(null);

            particle.Play();

            Destroy(particle.gameObject, particle.main.duration + particle.main.startLifetime.constantMax);
        }

        Destroy(gameObject);
    }

    public float GetCollectibleValue()
    {
        return collectibleValue;
    }
}
