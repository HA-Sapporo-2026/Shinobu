
using UnityEngine;
using UnityEditor;

public static class EnemyRouteEditor
{
    public static void HandleSceneGUI(
        EnemyPlacementWindow.EditMode mode,
        LayerMask groundLayers)
    {
        if (mode != EnemyPlacementWindow.EditMode.AddWaypoint)
            return;

        GameObject selected = Selection.activeGameObject;

        if (selected == null)
            return;

        EnemyRouteData routeData =
            selected.GetComponent<EnemyRouteData>();

        if (routeData == null ||
            routeData.WaypointParent == null)
            return;

        DrawWaypoints(routeData);

        HandleAddWaypoint(routeData, groundLayers);
    }

    private static void HandleAddWaypoint(
        EnemyRouteData routeData,
        LayerMask groundLayers)
    {
        Event e = Event.current;

        if (e.alt)
            return;

        HandleUtility.AddDefaultControl(
            GUIUtility.GetControlID(FocusType.Passive)
        );

        if (e.type != EventType.MouseDown || e.button != 0)
            return;

        Ray ray = HandleUtility.GUIPointToWorldRay(
            e.mousePosition
        );

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            1000f,
            groundLayers))
            return;

        AddWaypoint(routeData, hit.point);

        e.Use();
    }

    private static void AddWaypoint(
        EnemyRouteData routeData,
        Vector3 position)
    {
        Transform parent = routeData.WaypointParent;

        GameObject point = new GameObject(
            "Point_" + parent.childCount
        );

        Undo.RegisterCreatedObjectUndo(
            point,
            "Add Waypoint"
        );

        Undo.SetTransformParent(
            point.transform,
            parent,
            "Set Waypoint Parent"
        );

        point.transform.position = position;

        Selection.activeGameObject =
            routeData.gameObject;

        SceneView.RepaintAll();
    }

    private static void DrawWaypoints(
        EnemyRouteData routeData)
    {
        Transform parent = routeData.WaypointParent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform point = parent.GetChild(i);

            Handles.color = Color.yellow;

            float size =
                HandleUtility.GetHandleSize(point.position) * 0.15f;

            Handles.SphereHandleCap(
                0,
                point.position,
                Quaternion.identity,
                size,
                EventType.Repaint
            );

            Handles.Label(
                point.position + Vector3.up * size,
                "Point_" + i
            );

            EditorGUI.BeginChangeCheck();

            Vector3 newPosition = Handles.PositionHandle(
                point.position,
                Quaternion.identity
            );

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(
                    point,
                    "Move Waypoint"
                );

                point.position = newPosition;
            }

            if (i < parent.childCount - 1)
            {
                Handles.color = Color.cyan;

                Handles.DrawLine(
                    point.position,
                    parent.GetChild(i + 1).position
                );
            }
        }
    }

    public static void DeleteSelectedWaypoint()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
            return;

        Transform parent = selected.transform.parent;

        if (parent == null || parent.name != "Waypoints")
            return;

        Undo.DestroyObjectImmediate(selected);

        SceneView.RepaintAll();
    }
}
