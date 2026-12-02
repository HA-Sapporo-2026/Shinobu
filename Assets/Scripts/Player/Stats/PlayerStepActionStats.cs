using UnityEngine;

public class PlayerStepActionStats : MonoBehaviour
{
    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] float stepDistance;

    [SerializeField] float wallCollisionToleranceRange = 0.5f;

    [SerializeField] float stepTime;

    [SerializeField] PlayerAlterEgoManager playerAlterEgoManager;

    [SerializeField] float alterEgoTime;

    public Rigidbody Rigidbody3d => rigidbody3d;
    

}
