using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Pickable))]
public class PickablePoseEditor : Editor
{
    private bool editing;

    public override void OnInspectorGUI()
    {
        if (DrawDefaultInspector()) PreviewHeldPose();
        editing = GUILayout.Toggle(editing, "Edit Hand Pivot", "Button");
        if (editing)
            EditorGUILayout.HelpBox("Drag the grip in Scene view. Position and rotation offsets adjust how the item sits in the hand.", MessageType.Info);
    }

    private void OnSceneGUI()
    {
        if (!editing) return;
        serializedObject.Update();
        var pivot = serializedObject.FindProperty("handPivot");
        var item = ((Pickable)target).transform;
        Vector3 position = item.TransformPoint(pivot.vector3Value);
        Handles.Label(position, "Hand pivot");
        EditorGUI.BeginChangeCheck();
        Vector3 moved = Handles.PositionHandle(position, item.rotation);
        if (!EditorGUI.EndChangeCheck()) return;
        pivot.vector3Value = item.InverseTransformPoint(moved);
        serializedObject.ApplyModifiedProperties();
        PreviewHeldPose();
    }

    private void PreviewHeldPose()
    {
        if (!Application.isPlaying) return;
        var item = (Pickable)target;
        var inventory = item.GetComponentInParent<InventoryNew>();
        if (inventory && inventory.HeldObject == item.gameObject) item.ApplyHandPose();
    }
}
