using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;


public class SampleUniTask : MonoBehaviour
{
    CancellationTokenSource cts; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cts = new CancellationTokenSource();

        //HelloAsync(destroyCancellationToken).Forget();
        WorldAsync(cts.Token).Forget();
    }

    private void Update()
    {
        if(Keyboard.current.enterKey.wasPressedThisFrame)
        {
            cts?.Cancel();
            cts = null;
        }
    }

    async UniTask HelloAsync(CancellationToken ct)
    {
        await UniTask.WaitForSeconds(2.0f, cancellationToken : ct);
        Debug.Log("Hello");
    }

    async UniTask WorldAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            Debug.Log("Hello World");
            await UniTask.Yield(ct);
        }
    }

}
