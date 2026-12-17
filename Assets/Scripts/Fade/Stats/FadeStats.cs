using UnityEngine;

public class FadeStats : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;

    [SerializeField] float startMoveSpeed;

    [SerializeField] float startPosition;

    [SerializeField] float stopPosition;

    [SerializeField] float acceleration;

    public RectTransform RectTransform => rectTransform;

    public float StartMoveSpeed => startMoveSpeed;

    public float StartPosition => startPosition;

    public float StopPosition => stopPosition;

    public float Acceleration => acceleration; 
}
