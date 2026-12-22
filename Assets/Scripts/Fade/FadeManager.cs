using Cysharp.Threading.Tasks;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class FadeManager : SingletonMonoBehaviour<FadeManager>
{
    [SerializeField] FadeTransition[] fadeTransitions; 

    public void FadeIn()
    {
        UniTask.WhenAll(fadeTransitions[0].FadeInAsync(destroyCancellationToken),
            fadeTransitions[1].FadeInAsync(destroyCancellationToken),
            fadeTransitions[2].FadeInAsync(destroyCancellationToken),
            fadeTransitions[3].FadeInAsync(destroyCancellationToken)).Forget();
    }

    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            FadeIn();
        }
    }
}
