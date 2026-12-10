using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerDamegeTriger : MonoBehaviour
{
    [SerializeField] PlayerStateMachine playerStateMachine;

   
    private void OnTriggerEnter(Collider other)
    {
        playerStateMachine?.OnDamage(other);
    }
}
