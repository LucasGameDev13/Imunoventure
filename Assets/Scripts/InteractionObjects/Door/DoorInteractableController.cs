using System.Collections;
using UnityEngine;

public class DoorInteractableController : MonoBehaviour
{
    [Header("Door")]
    [SerializeField][Range(-1, 1)] private float xDirection;
    [SerializeField][Range(-1, 1)] private float yDirection;
    [SerializeField][Range(0, 15)] private float maxX;
    [SerializeField][Range(0, 15)] private float maxY;
    [SerializeField] private float moveSpeed = 2f;

    private bool isOpened;

    public void SetOpen(bool open)
    {
        if (!open || isOpened) return;

        isOpened = true;
        StartCoroutine(OpenDoorToggle());
    }

    private IEnumerator OpenDoorToggle()
    {
        Vector3 target = transform.position + new Vector3(
            xDirection * maxX,
            yDirection * maxY,
            0f
        );

        while ((transform.position - target).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
    }
}

