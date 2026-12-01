
using UnityEngine;
using UnityEditor;

/// <summary>
/// 敵配置ツールのエディターウィンドウ
/// 敵の配置と敵の行動ルート編集を行うツール
/// </summary>
public class EnemyPlacementWindow : EditorWindow
{
    /// <summary>
    /// エディターの編集モード
    /// </summary>
    public enum EditMode
    {
        /// <summary>編集なし</summary>
        None,
        /// <summary>敵配置モード</summary>
        PlaceEnemy,
        /// <summary>ルート（ウェイポイント）編集モード</summary>
        AddWaypoint
    }

    /// <summary>現在のエディット状態</summary>
    public static EditMode CurrentMode;

    /// <summary>配置する敵プレハブ</summary>
    private GameObject enemyPrefab;

    /// <summary>地面として扱うレイヤーマスク</summary>
    private LayerMask groundLayers = ~0;

    /// <summary>
    /// ツールメニューから敵配置ウィンドウを開く
    /// </summary>
    [MenuItem("Tools/Enemy Placement Tool")]
    private static void Open()
    {
        GetWindow<EnemyPlacementWindow>(
            "Enemy Placement"
        );
    }

    /// <summary>
    /// ウィンドウが有効化されたときに呼び出される
    /// シーンビューのイベントハンドラを登録
    /// </summary>
    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    /// <summary>
    /// ウィンドウが無効化されたときに呼び出される
    /// シーンビューのイベントハンドラを解除し、編集モードをリセット
    /// </summary>
    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        CurrentMode = EditMode.None;
    }

    /// <summary>
    /// ウィンドウのGUI描画
    /// ツール設定と操作ボタンを表示
    /// </summary>
    private void OnGUI()
    {
        // タイトル表示
        GUILayout.Label(
            "Enemy Placement Tool",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space();

        // 敵プレハブの選択欄
        enemyPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Enemy Prefab",
            enemyPrefab,
            typeof(GameObject),
            false
        );

        // 地面レイヤーの選択欄
        groundLayers = LayerMaskField(
            "Ground Layers",
            groundLayers
        );

        EditorGUILayout.Space();

        // 敵配置モード切り替えボタン
        if (GUILayout.Button("敵の設置"))
            CurrentMode = EditMode.PlaceEnemy;

        // ルート編集モード切り替えボタン
        if (GUILayout.Button("ルート設定"))
            CurrentMode = EditMode.AddWaypoint;

        // 編集モード終了ボタン
        if (GUILayout.Button("編集モード終了"))
            CurrentMode = EditMode.None;

        EditorGUILayout.Space();

        // 現在のモード表示
        EditorGUILayout.LabelField(
            "Current Mode",
            CurrentMode.ToString()
        );

        // 選択中の敵オブジェクト表示
        EditorGUILayout.LabelField(
            "Selected Enemy",
            Selection.activeGameObject != null
                ? Selection.activeGameObject.name
                : "None"
        );
    }

    /// <summary>
    /// シーンビューのGUIイベント処理
    /// 敵配置ツールとルート編集ツールの処理を委譲
    /// </summary>
    /// <param name="sceneView">シーンビューコンポーネント</param>
    private void OnSceneGUI(SceneView sceneView)
    {
        // 敵配置ツールのシーンGUI処理を呼び出し
        EnemyPlacementTool.HandleSceneGUI(
            CurrentMode,
            enemyPrefab,
            groundLayers
        );

        // 敵ルート編集ツールのシーンGUI処理を呼び出し
        EnemyRouteEditor.HandleSceneGUI(
            CurrentMode,
            groundLayers
        );
    }

    /// <summary>
    /// レイヤーマスクをGUIで選択できるカスタムフィールド
    /// Unity標準のマスクフィールドをレイヤーマスク対応に変換
    /// </summary>
    /// <param name="label">GUIラベル</param>
    /// <param name="selected">現在選択されているレイヤーマスク</param>
    /// <returns>ユーザーが選択したレイヤーマスク</returns>
    private LayerMask LayerMaskField(
        string label,
        LayerMask selected)
    {
        // エディタで定義されているすべてのレイヤー名を取得
        string[] layers =
            UnityEditorInternal.InternalEditorUtility.layers;

        // GUIマスクフィールド用の表示用マスクを初期化
        int displayedMask = 0;

        // 選択されたレイヤーマスクを表示用マスクに変換
        // レイヤー一覧のインデックスとレイヤービット位置を合わせる
        for (int i = 0; i < layers.Length; i++)
        {
            int layer = LayerMask.NameToLayer(layers[i]);

            if ((selected.value & (1 << layer)) != 0)
                displayedMask |= 1 << i;
        }

        // GUIマスクフィールドでユーザー選択を取得
        displayedMask = EditorGUILayout.MaskField(
            label,
            displayedMask,
            layers
        );

        // GUIマスクフィールドの選択を実際のレイヤーマスクに変換
        int actualMask = 0;

        for (int i = 0; i < layers.Length; i++)
        {
            if ((displayedMask & (1 << i)) != 0)
            {
                int layer = LayerMask.NameToLayer(layers[i]);
                actualMask |= 1 << layer;
            }
        }

        // 選択結果を設定して返却
        selected.value = actualMask;
        return selected;
    }
}
