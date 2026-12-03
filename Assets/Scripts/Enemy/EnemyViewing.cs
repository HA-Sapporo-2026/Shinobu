using System.Collections.Generic;
using UnityEngine;

public class EnemyViewing : MonoBehaviour
{
    // 扇状に飛ばすRayの本数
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

    // 各レイの終点（ワールド座標）
    public Vector3[] RayEndPoints { get; private set; }

    // 検知したCollider
    HashSet<Collider> hitColliders = new HashSet<Collider>();

<<<<<<< HEAD
=======
    // RaycastNonAlloc用の配列
    RaycastHit[] hits = new RaycastHit[10];

>>>>>>> feature/enemy-to-chase-v2
    private void Awake()
    {
        int count = Mathf.Max(2, rayCount);

        RayEndPoints = new Vector3[count];
    }

<<<<<<< HEAD
    public HashSet<Collider> ColliderGet(float angle,float distance)
=======
    public bool TryGetPlayerInRange(float angle, float distance)
>>>>>>> feature/enemy-to-chase-v2
    {
        this.angle = angle;
        this.distance = distance;

        hitColliders.Clear();

        Vector3 origin =
            transform.position + Vector3.up * rayOriginYOffset;

        int pointCount = RayEndPoints.Length;

        for (int i = 0; i < pointCount; i++)
        {
            float rayAngle;

            if (Mathf.Approximately(angle, 360f))
            {
                rayAngle = -180f + (360f / pointCount) * i;
            }
            else
            {
                rayAngle = -angle / 2f + (angle / (pointCount - 1)) * i;
            }

            // 敵の正面を基準にRayを回転
            Vector3 direction = Quaternion.AngleAxis(rayAngle, Vector3.up) * transform.forward;

<<<<<<< HEAD
            // 指定距離内でRayに当たったColliderをすべて取得する
            RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance);
            float nearestHitDistance = float.PositiveInfinity;
            Vector3 endPosition = origin + direction * distance;
            Collider nearestBlocker = null; // 最も近い障害物

            // すべてのヒットから最も近いものを見つける
            foreach (RaycastHit hit in hits)
            {
=======
            int hitCount = Physics.RaycastNonAlloc(origin,direction,hits,distance);

            float nearestHitDistance = float.PositiveInfinity;

            Vector3 endPosition = origin + direction * distance;

            Collider nearestBlocker = null;

            // すべてのヒットから最も近い障害物を探す
            for (int j = 0; j < hitCount; j++)
            {
                RaycastHit hit = hits[j];

>>>>>>> feature/enemy-to-chase-v2
                Collider hitCollider = hit.collider;

                // 自分自身や子オブジェクトのColliderを除外
                if (hitCollider.transform == transform ||
                    hitCollider.transform.IsChildOf(transform))
                {
                    continue;
                }

                // Playerに当たった場合は検知対象に追加
                if (hitCollider.gameObject.name == "Player")
                {
<<<<<<< HEAD
=======
                    hitColliders.Add(hitCollider);

>>>>>>> feature/enemy-to-chase-v2
                    continue;
                }

                // 最も近い障害物を記録
                if (hit.distance < nearestHitDistance)
                {
                    nearestHitDistance = hit.distance;
                    
                    endPosition = hit.point;

                    nearestBlocker = hitCollider;
                }
            }

            // 最も近い障害物を検知対象に追加
            if (nearestBlocker != null)
            {
                hitColliders.Add(nearestBlocker);
            }

            // Rayの終点を保存
            RayEndPoints[i] = endPosition;
        }

<<<<<<< HEAD
        return hitColliders;
=======
        // Playerを検知しているか
        return hitColliders.Any(
            c => c.gameObject.name == "Player"
        );
>>>>>>> feature/enemy-to-chase-v2
    }
}