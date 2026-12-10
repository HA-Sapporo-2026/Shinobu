using UnityEngine;

public class PlayerDamageStats : MonoBehaviour
{
    [SerializeField] float damegeTime;

    [SerializeField] float knockbackDistance;

    [SerializeField] float rotationSpeed;

    [SerializeField] Rigidbody rigidbody3d;

    [SerializeField] int health;

    public float DamegaTime => damegeTime;

    public float KnockbackDistance => knockbackDistance;

    public Rigidbody Rigidbody3d => rigidbody3d;

    public float RotationSpeed => rotationSpeed;

    public int Health => health;
}
