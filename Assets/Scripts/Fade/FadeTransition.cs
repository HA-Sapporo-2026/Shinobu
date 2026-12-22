using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

public class FadeTransition : MonoBehaviour
{
    RectTransform rectTransform;

    [SerializeField] float startMoveSpeed;

    [SerializeField] float stopPosition;

    [SerializeField] float startPosition;

    float moveSpeed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public async UniTask FadeInAsync(CancellationToken ct)
    {
        moveSpeed = startMoveSpeed;

        gameObject.SetActive(true);

        Vector2 anchored = rectTransform.anchoredPosition;

        while (!ct.IsCancellationRequested)
        {
            anchored.x += moveSpeed * Time.deltaTime;

            moveSpeed += 5.0f;

            if (Mathf.Abs(anchored.x) <= Mathf.Abs(stopPosition))
            {
                anchored.x = stopPosition;
                break;
            }

            rectTransform.anchoredPosition = anchored;

            await UniTask.Yield(ct);
        }
   }

    public async UniTask FadeOutAsync(CancellationToken ct)
    {
        moveSpeed = startMoveSpeed;

        gameObject.SetActive(true);

        Vector2 anchored = rectTransform.anchoredPosition;

        while (!ct.IsCancellationRequested)
        {
            anchored.x -= moveSpeed * Time.deltaTime;

            moveSpeed -= 5.0f;

            if (Mathf.Abs(anchored.x) >= Mathf.Abs(startPosition))
            {
                anchored.x = startPosition;
                break;
            }

            rectTransform.anchoredPosition = anchored;

            await UniTask.Yield(ct);
        }
    }


}
