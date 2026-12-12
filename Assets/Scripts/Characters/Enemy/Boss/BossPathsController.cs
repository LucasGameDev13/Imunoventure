using UnityEngine;

public class BossPathsController : MonoBehaviour
{
    private Transform[] waypoints;

    public int Count => waypoints.Length;

    private void Awake()
    {
        // Pega os filhos na ordem da hierarquia (Path_Way_(0) ... Path_Way_(7)).
        waypoints = new Transform[transform.childCount];

        for (int i = 0; i < waypoints.Length; i++)
        {
            waypoints[i] = transform.GetChild(i);
        }
    }

    public Vector2 GetPoint(int index)
    {
        return waypoints[index].position;
    }

    public int GetNearestIndex(Vector2 position)
    {
        int nearest = 0;
        float best = float.MaxValue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            float dist = Vector2.Distance(position, waypoints[i].position);

            if (dist < best)
            {
                best = dist;
                nearest = i;
            }
        }

        return nearest;
    }

    private void OnDrawGizmos()
    {
        int count = transform.childCount;

        if (count == 0) return;

        Gizmos.color = Color.green;

        for (int i = 0; i < count; i++)
        {
            Vector3 current = transform.GetChild(i).position;
            Vector3 next = transform.GetChild((i + 1) % count).position;

            Gizmos.DrawWireSphere(current, 0.2f);
            Gizmos.DrawLine(current, next);
        }
    }
}
