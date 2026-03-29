#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class MaterialFixer : EditorWindow
{
    [MenuItem("Tools/Fix Pink Materials")]
    public static void FixMaterials()
    {
        // 1. Path to the pink materials
        string path = "Assets/BattleRoyaleDuoPAPBR/Material";
        
        // 2. Find the correct URP Shader
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            urpLit = Shader.Find("Universal Render Pipeline/Simple Lit");
        }

        if (urpLit == null)
        {
            Debug.LogError(">>> ERROR: URP Lit shader not found! Make sure URP is installed in your project.");
            return;
        }

        // 3. Get all .mat files in the folder
        string[] searchPath = { path };
        string[] guids = AssetDatabase.FindAssets("t:Material", searchPath);

        int count = 0;
        foreach (string guid in guids)
        {
            string matPath = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

            if (mat != null)
            {
                // FORCE THE SHADER CHANGE
                mat.shader = urpLit;
                EditorUtility.SetDirty(mat);
                count++;
            }
        }

        // 4. Save and project refresh
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log(">>> SUCCESS: Fixed " + count + " materials in: " + path);
    }
}
#endif
