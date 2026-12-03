using UnityEngine;

public class EnemyManager : SingletonMonoBehaviour<EnemyManager>
{
    [SerializeField] GameObject target;

    public GameObject Target => target;

    protected override void OnAwake()
    {
        if(target == null)
        {
            Debug.Log("ターゲットが指定されていません");
        }
    }
}