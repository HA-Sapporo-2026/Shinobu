using System.Linq;
using UnityEngine;

public class EnemyRouteData : MonoBehaviour
{
    [SerializeField]
    private Transform waypointParent;

    public Transform WaypointParent => waypointParent;

    public Vector3[] GetWaypoints()
    {
        if (waypointParent == null)
            return new Vector3[0];

        return waypointParent
            .Cast<Transform>()
            .Select(point => point.position)
            .ToArray();
    }

    public void SetWaypointParent(Transform parent)
    {
        waypointParent = parent;
    }

    public void DeleteWaypoints()
    {
        if (waypointParent != null)
        {
            Destroy(waypointParent.gameObject);
            waypointParent = null;
        }
    }
}
