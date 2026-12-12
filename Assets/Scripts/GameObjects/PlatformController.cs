using UnityEngine;

public class PlatformController : MonoBehaviour
{

    [SerializeField][Range(-1, 1)] private float directionX = 0;
    [SerializeField][Range(-1, 1)] private float directionY = 0;
    [SerializeField] private float distance = 3f;
    [SerializeField] private float speed = 1f;

    private Vector3 startPos;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void FixedUpdate()
    {
        if (distance <= 0f) return;

        float time = Time.time * speed;

        float pingPong = Mathf.PingPong(time, distance * 2f);

        float offset = pingPong - distance;

        Vector3 targetPos = startPos + new Vector3(directionX * offset, directionY * offset, 0f);

        rb.MovePosition(targetPos);
    }
}

