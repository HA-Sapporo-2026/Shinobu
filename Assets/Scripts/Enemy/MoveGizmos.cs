using UnityEngine;
using UnityEngine.UIElements;

public class MoveGizmos : MonoBehaviour
{

    [SerializeField] EnemyNormalStats enemyMove;

    private void OnDrawGizmos()
    {
        for (int i = 0; i < enemyMove.Waypoint.Length - 1; i++)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(enemyMove.Waypoint[i], enemyMove.Waypoint[i + 1]);
        }
    }
}
