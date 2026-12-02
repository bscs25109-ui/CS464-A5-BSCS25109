#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class CoinVisualSetup
{
    [MenuItem("Tools/Dead Zone/Setup Selected Coin Visual")]
    private static void SetupSelectedCoin()
    {
        GameObject coin = Selection.activeGameObject;

        if (coin == null)
        {
            EditorUtility.DisplayDialog("Coin Setup", "Select your Coin root GameObject first.", "OK");
            return;
        }

        Transform visual = coin.transform.Find("Visual");
        if (visual == null)
        {
            GameObject visualObject = new GameObject("Visual");
            visual = visualObject.transform;
            visual.SetParent(coin.transform, false);
        }

        Transform meshTransform = visual.Find("CoinMesh");
        GameObject meshObject;

        if (meshTransform == null)
        {
            meshObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            meshObject.name = "CoinMesh";
            meshObject.transform.SetParent(visual, false);
        }
        else
        {
            meshObject = meshTransform.gameObject;
        }

        meshObject.transform.localPosition = Vector3.zero;
        meshObject.transform.localRotation = Quaternion.identity;
        meshObject.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);

        Collider childCollider = meshObject.GetComponent<Collider>();
        if (childCollider != null)
            Object.DestroyImmediate(childCollider);

        Renderer childRenderer = meshObject.GetComponent<Renderer>();
        Material existingMaterial = null;

        // Reuse the root's current material when possible.
        Renderer rootRenderer = coin.GetComponent<Renderer>();
        if (rootRenderer != null && rootRenderer.sharedMaterial != null)
            existingMaterial = rootRenderer.sharedMaterial;

        if (existingMaterial == null)
        {
            string folder = "Assets/DeadZoneCoin/Materials";
            if (!AssetDatabase.IsValidFolder(folder))
            {
                if (!AssetDatabase.IsValidFolder("Assets/DeadZoneCoin"))
                    AssetDatabase.CreateFolder("Assets", "DeadZoneCoin");
                AssetDatabase.CreateFolder("Assets/DeadZoneCoin", "Materials");
            }

            const string materialPath = "Assets/DeadZoneCoin/Materials/CoinMaterial.mat";
            existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

            if (existingMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Unlit/Color");

                existingMaterial = new Material(shader);
                existingMaterial.name = "CoinMaterial";
                if (existingMaterial.HasProperty("_BaseColor"))
                    existingMaterial.SetColor("_BaseColor", new Color(1f, 0.72f, 0.12f));
                if (existingMaterial.HasProperty("_Color"))
                    existingMaterial.SetColor("_Color", new Color(1f, 0.72f, 0.12f));

                AssetDatabase.CreateAsset(existingMaterial, materialPath);
            }
        }

        childRenderer.sharedMaterial = existingMaterial;

        PickupSpin spin = coin.GetComponent<PickupSpin>();
        if (spin == null)
            spin = Undo.AddComponent<PickupSpin>(coin);

        spin.SetVisual(visual);

        Undo.RegisterFullObjectHierarchyUndo(coin, "Setup Coin Visual");
        EditorUtility.SetDirty(coin);
        EditorUtility.SetDirty(spin);
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = coin;
        EditorUtility.DisplayDialog(
            "Coin Setup Complete",
            "Created/updated Visual > CoinMesh and attached PickupSpin.\n\n" +
            "Your root Coin collider and Coin.cs were left untouched.\n" +
            "Check the coin in the Scene before disabling the old root MeshRenderer.",
            "OK"
        );
    }

    [MenuItem("Tools/Dead Zone/Setup Selected Coin Visual", true)]
    private static bool ValidateSetup()
    {
        return Selection.activeGameObject != null;
    }
}
#endif
