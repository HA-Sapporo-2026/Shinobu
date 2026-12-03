using UnityEngine;
using UnityEditor;

/// <summary>
/// シーンビュー上での敵配置ツール
/// マウスクリックで敵プレハブをシーンに配置します
/// </summary>
public static class EnemyPlacementTool
{
    /// <summary>
    /// シーンGUIのイベント処理
    /// 敵配置モード時にマウスクリック入力を受け付け、地面クリック位置に敵を配置
    /// </summary>
    /// <param name="mode">編集モード</param>
    /// <param name="enemyPrefab">配置する敵のプレハブ</param>
    /// <param name="groundLayers">地面レイキャストの対象レイヤーマスク</param>
    public static void HandleSceneGUI(
        EnemyPlacementWindow.EditMode mode,
        GameObject enemyPrefab,
        LayerMask groundLayers)
    {
        // 敵配置モード以外は処理しない
        if (mode != EnemyPlacementWindow.EditMode.PlaceEnemy)
            return;

        Event e = Event.current;

        // Alt キーが押されている場合は処理をスキップ
        if (e.alt)
            return;

        // GUIコントロール ID を取得しアクティブにする
        HandleUtility.AddDefaultControl(
            GUIUtility.GetControlID(FocusType.Passive)
        );

        // マウスの左クリック以外は処理しない
        if (e.type != EventType.MouseDown || e.button != 0)
            return;

        // マウスカーソル位置からワールド空間のレイを生成
        Ray ray = HandleUtility.GUIPointToWorldRay(
            e.mousePosition
        );

        // レイとグラウンドの交差点を取得
        if (!TryGetPosition(ray, groundLayers, out Vector3 position))
            return;

        // 取得した位置に敵を配置
        PlaceEnemy(enemyPrefab, position);

        // イベントを使用済みにする
        e.Use();
    }

    /// <summary>
    /// レイとグラウンドの交差点を取得
    /// </summary>
    /// <param name="ray">ワールド空間のレイ</param>
    /// <param name="groundLayers">レイキャストの対象レイヤーマスク</param>
    /// <param name="position">交差点のワールド座標（交差がない場合は Vector3.zero）</param>
    /// <returns>交差点が見つかった場合は true、見つからない場合は false</returns>
    private static bool TryGetPosition(
        Ray ray,
        LayerMask groundLayers,
        out Vector3 position)
    {
        // 1000 単位の距離内でグラウンドとの交差判定を実施
        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            1000f,
            groundLayers))
        {
            position = hit.point;
            return true;
        }

        position = Vector3.zero;
        return false;
    }

    /// <summary>
    /// 指定位置に敵を配置し初期設定を行う
    /// </summary>
    /// <param name="prefab">配置する敵プレハブ</param>
    /// <param name="position">配置位置のワールド座標</param>
    private static void PlaceEnemy(
        GameObject prefab,
        Vector3 position)
    {
        // プレハブが設定されているかチェック
        if (prefab == null)
        {
            Debug.LogWarning("Enemy Prefabが設定されていません。");
            return;
        }

        // プレハブをインスタンス化
        GameObject enemy =
            PrefabUtility.InstantiatePrefab(prefab) as GameObject;

        // インスタンス化に失敗した場合は早期リターン
        if (enemy == null)
            return;

        // Undo システムに敵オブジェクトの生成を登録
        Undo.RegisterCreatedObjectUndo(
            enemy,
            "敵の設置"
        );

        // 敵をクリック位置に移動
        enemy.transform.position = position;

        // 敵のルートデータコンポーネントを取得
        EnemyRouteData routeData =
            enemy.GetComponent<EnemyRouteData>();

        // ルートデータが存在しない場合は新規作成
        if (routeData == null)
        {
            routeData = Undo.AddComponent<EnemyRouteData>(
                enemy
            );
        }

        // ウェイポイント用の親オブジェクトを作成
        GameObject waypointObject = new GameObject(
            "Waypoints"
        );

        // Undo システムにウェイポイントオブジェクトの生成を登録
        Undo.RegisterCreatedObjectUndo(
            waypointObject,
            "Create Waypoints"
        );

        // ウェイポイントオブジェクトを敵の子オブジェクトとして設定
        Undo.SetTransformParent(
            waypointObject.transform,
            enemy.transform,
            "Set Waypoint Parent"
        );

        // ウェイポイントオブジェクトのローカル位置を敵の位置に設定
        waypointObject.transform.localPosition = Vector3.zero;

        // ルートデータコンポーネントの変更を Undo/Redo システムに登録
        Undo.RecordObject(routeData, "Set Waypoint Parent");

        // ルートデータにウェイポイント親を設定
        routeData.SetWaypointParent(
            waypointObject.transform
        );

        // ルートデータコンポーネントは変更済みとしてマーク
        EditorUtility.SetDirty(routeData);

        // 敵オブジェクトをシーンビューで選択
        Selection.activeGameObject = enemy;

        // シーンビューを再描画
        SceneView.RepaintAll();
    }
}
