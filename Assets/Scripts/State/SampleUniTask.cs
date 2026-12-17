using Cysharp.Threading.Tasks;
using System.Collections;
using UnityEngine;

public class SampleUniTask : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartCoroutine(FooCoroutine());

        FooAsync().Forget();
    }


    IEnumerator FooCoroutine()
    {
        Debug.Log("Coroutine.Enter");
        yield return new WaitForSeconds(1f);
        Debug.Log("Coroutine.Exit");
    }

    async UniTask FooAsync()
    {
        Debug.Log("Unitask.Enter");
        await UniTask.WaitForSeconds(1.0f);
        Debug.Log("BarAsync Srart");
        int value = await BarAsync();
        Debug.Log($"Unitask.Exit:{value}");
    }

    async UniTask<int> BarAsync()
    {
        Debug.Log("BarAsync.Enter");
        await UniTask.WaitForSeconds(1.0f);
        Debug.Log("BarAsync.Exit");
        return 1;
    }
}
