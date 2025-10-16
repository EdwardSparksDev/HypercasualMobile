using UnityEditor;
using UnityEditorInternal;
using UnityEngine;


public class GroundSnap : EditorWindow
{
    #region Data
    const int uniformPadding = 10;

    LayerMask layers;

    bool useObjectScaleAsOffset = true;
    #endregion


    #region Methods
    [MenuItem("Tools/Ground Snap %g")]
    static void CreateGroundSnap()
    {
        GetWindow<GroundSnap>();
    }


    private void OnGUI()
    {
        RectOffset padding = new RectOffset(uniformPadding, uniformPadding, uniformPadding, uniformPadding);
        Rect area = new Rect(padding.right, padding.top, position.width - (padding.right + padding.left),
            position.height - (padding.top + padding.bottom));

        GUILayout.BeginArea(area);

        GUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Layermask", GUILayout.MaxWidth(150));
        LayerMask tempMask = EditorGUILayout.MaskField(InternalEditorUtility.LayerMaskToConcatenatedLayersMask(layers),
            InternalEditorUtility.layers);
        layers = InternalEditorUtility.ConcatenatedLayersMaskToLayerMask(tempMask);
        GUILayout.EndHorizontal();

        EditorGUILayout.Space(uniformPadding);
        useObjectScaleAsOffset = EditorGUILayout.Toggle("Use Objects Scale", useObjectScaleAsOffset);
        EditorGUILayout.Space(uniformPadding);

        if (GUILayout.Button("Snap To Ground"))
            SnapToGround();

        if (Selection.objects.Length > 0)
        {
            GUI.enabled = false;
            EditorGUILayout.LabelField("Selection count: " + Selection.objects.Length);
        }
        GUILayout.EndArea();
    }


    private void SnapToGround()
    {
        var selection = Selection.gameObjects;
        RaycastHit hit;

        for (var i = selection.Length - 1; i >= 0; --i)
        {
            var selected = selection[i];

            if (Physics.Raycast(selected.transform.position, Vector3.down, out hit, float.MaxValue, layers))
            {
                Undo.RecordObject(selected.transform, "Ground Snap - Set Transform");
                selected.transform.position = hit.point;
            }
        }
    }
    #endregion
}
