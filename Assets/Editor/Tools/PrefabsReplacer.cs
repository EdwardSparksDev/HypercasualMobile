using UnityEditor;
using UnityEngine;


public class PrefabsReplacer : EditorWindow
{
    #region Data
    const int uniformPadding = 10;

    GameObject prefab;

    bool keepParent = true;
    bool keepRotation = true;
    bool keepScale = true;
    #endregion


    #region Methods
    [MenuItem("Tools/Prefab Replacer %h")]
    static void CreatePrefabReplacer()
    {
        GetWindow<PrefabsReplacer>();
    }


    private void OnGUI()
    {
        RectOffset padding = new RectOffset(uniformPadding, uniformPadding, uniformPadding, uniformPadding);
        Rect area = new Rect(padding.right, padding.top, position.width - (padding.right + padding.left),
            position.height - (padding.top + padding.bottom));

        GUILayout.BeginArea(area);
        prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);

        DisplayKeepSettings();

        if (GUILayout.Button("Replace"))
            ReplaceWithPrefabs();

        if (Selection.objects.Length > 0)
        {
            GUI.enabled = false;
            EditorGUILayout.LabelField("Selection count: " + Selection.objects.Length);
        }
        GUILayout.EndArea();
    }


    private void DisplayKeepSettings()
    {
        EditorGUILayout.Space(uniformPadding);
        keepParent = EditorGUILayout.Toggle("Keep Parent", keepParent);
        keepRotation = EditorGUILayout.Toggle("Keep Rotation", keepRotation);
        keepScale = EditorGUILayout.Toggle("Keep Scale", keepScale);
        EditorGUILayout.Space(uniformPadding);
    }


    private void ReplaceWithPrefabs()
    {
        GameObject[] selection = Selection.gameObjects;

        for (int i = selection.Length - 1; i >= 0; --i)
            Undo.SetSiblingIndex(selection[i].transform, selection[i].transform.GetSiblingIndex(), "Prefab Replacer - Save Sibling Index");

        for (int i = selection.Length - 1; i >= 0; --i)
        {
            GameObject selected = selection[i];
            PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(prefab);
            GameObject newObject;

            if (prefabType == PrefabAssetType.Regular)
                newObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            else
            {
                newObject = Instantiate(prefab);
                newObject.name = prefab.name;
            }

            if (newObject == null)
            {
                Debug.LogError("Error instantiating prefab!");
                break;
            }

            Undo.RegisterCreatedObjectUndo(newObject, "Prefab Replacer - Created Object");

            ApplyObjectProperties(newObject, selected);

            Undo.DestroyObjectImmediate(selected);
        }
    }


    private void ApplyObjectProperties(GameObject newObject, GameObject selected)
    {
        if (keepParent)
            newObject.transform.parent = selected.transform.parent;

        newObject.transform.localPosition = selected.transform.localPosition;

        if (keepRotation)
            newObject.transform.localRotation = selected.transform.localRotation;

        if (keepScale)
            newObject.transform.localScale = selected.transform.localScale;

        newObject.transform.SetSiblingIndex(selected.transform.GetSiblingIndex());
    }
    #endregion
}
