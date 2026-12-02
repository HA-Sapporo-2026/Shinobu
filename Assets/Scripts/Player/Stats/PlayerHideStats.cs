using UnityEngine;

public class PlayerHideStats : MonoBehaviour
{
    [SerializeField] Transform hideTransform;

    [SerializeField] int rayPoints;

    [SerializeField] float rayOriginYOffset;

    [SerializeField] float wallDistance;

    [SerializeField] Rigidbody rigidbody3d;

    public Transform HideTransform => hideTransform; 

    public int RayPoints => rayPoints;

    public float RayOriginYOffset => rayOriginYOffset;

    public float WallDistance => wallDistance;

    public Rigidbody Rigidbody3d => rigidbody3d;

}
