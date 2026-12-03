using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyViewing : MonoBehaviour
{
    // 扇状に飛ばすRayの本数。終点を使ったメッシュ生成のため2本以上にする
    [SerializeField, Min(2)] int rayCount = 30; 

    // 敵の正面を中心としたRayの広がり角度
    [SerializeField, Range(0f, 360f)] float angle = 90f;

    // Rayの最大距離
    [SerializeField] float distance = 5f;

    // Ray発射位置のY軸オフセット
    [SerializeField] float rayOriginYOffset = 0.5f;

    // 扇形メッシュの色
    [SerializeField] Color color = Color.red;

    public Color Color => color;

    // 外部スクリプトから参照する設定値
    public float Angle => angle;
    public float Distance => distance;
    public int RayCount => rayCount;

    // 各レイの終点（ワールド座標）を外部（FanMeshGenerator）から参照できるように公開
    public Vector3[] RayEndPoints { get; private set; }

    HashSet<Collider> hitColliders = new HashSet<Collider>();

    RaycastHit[] hits = new RaycastHit[10];

    private void Awake()
    {
        int count = Mathf.Max(2, rayCount);
        RayEndPoints = new Vector3[count]; // 終点配列の初期化
    }

    public bool TryGetPlayerInRange(float angle, float distance, out Collider player)
    {
        player = null;

        this.angle = angle;
        this.distance = distance;

        hitColliders.Clear();
        Vector3 origin = transform.position + Vector3.up * rayOriginYOffset;

        for (int i = 0; i < RayEndPoints.Length; i++)
        {
            // 正面を中心に、扇の左端から右端まで均等にRayを配置する
            float rayAngle = Mathf.Lerp(-angle / 2f, angle / 2f, i / (float)(RayEndPoints.Length - 1));
            Vector3 direction = Quaternion.AngleAxis(rayAngle, Vector3.up) * transform.forward;

            // 指定距離内でRayに当たったColliderを配列の数だけ取得する
            int hitCount = Physics.RaycastNonAlloc(origin, direction,hits,distance);
            float nearestHitDistance = float.PositiveInfinity;
            Vector3 endPosition = origin + direction * distance;
            Collider nearestBlocker = null; // 最も近い障害

            // すべてのヒットから最も近いものを見つける
            for (int j = 0; j < hitCount; j++)
            {
                RaycastHit hit = hits[j];
                Collider hitCollider = hit.collider;
                // 自分自身や子オブジェクトのColliderは検知対象から除外する
                if (hitCollider.transform == transform || hitCollider.transform.IsChildOf(transform))
                {
                    continue;
                }

                nearestBlocker = hitCollider;

                if (hitCollider.name == "Player")
                {
                    player = hitCollider;
                    continue;
                }

                // 最も近いヒット情報を記録
                if (hit.distance < nearestHitDistance)
                {
                    nearestHitDistance = hit.distance;

                    endPosition = hit.point;
                }
            }

            // 最も近い障害物だけを検知対象に追加
            if (nearestBlocker != null)
            {
                hitColliders.Add(nearestBlocker);
            }

            // 計算した終点を配列に保存
            RayEndPoints[i] = endPosition;
        }

        return hitColliders.FirstOrDefault(c => c.gameObject.name == "Player");
    }

    public HashSet<Collider> ColliderGet(float angle, float distance)
    {
        this.angle = angle;
        this.distance = distance;

        hitColliders.Clear();
        Vector3 origin = transform.position + Vector3.up * rayOriginYOffset;

        for (int i = 0; i < RayEndPoints.Length; i++)
        {
            float rayAngle = Mathf.Lerp(-angle / 2f, angle / 2f, i / (float)(RayEndPoints.Length - 1));
            Vector3 direction = Quaternion.AngleAxis(rayAngle, Vector3.up) * transform.forward;

            int hitCount = Physics.RaycastNonAlloc(origin, direction, hits, distance);
            float nearestHitDistance = float.PositiveInfinity;
            Vector3 endPosition = origin + direction * distance;
            Collider nearestBlocker = null;

            for (int j = 0; j < hitCount; j++)
            {
                RaycastHit hit = hits[j];
                Collider hitCollider = hit.collider;
                if (hitCollider.transform == transform || hitCollider.transform.IsChildOf(transform))
                {
                    continue;
                }

                nearestBlocker = hitCollider;

                if (hit.distance < nearestHitDistance)
                {
                    nearestHitDistance = hit.distance;
                    endPosition = hit.point;
                }
            }

            if (nearestBlocker != null)
            {
                hitColliders.Add(nearestBlocker);
            }

            RayEndPoints[i] = endPosition;
        }

        return hitColliders;
    }

}