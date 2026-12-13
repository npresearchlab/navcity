// Warns when the free Unity Asset Store packs this project needs have not been imported.
// The packs are not included in the repository because their licence does not allow
// redistribution. See "Installation" in the repository README.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class NavCityAssetPackCheck
{
    // name, Asset Store link, GUID of one prefab from the pack that the task scenes use
    static readonly string[,] Packs =
    {
        { "Polygon City Pack - Environment and Interior [Free]", "https://assetstore.unity.com/packages/3d/polygon-city-pack-environment-and-interior-free-101685", "ba33f5f0a254c9443956b40146028648" },
        { "SimplePoly - Town Pack", "https://assetstore.unity.com/packages/3d/environments/simplepoly-town-pack-62400", "376c64c4248da1c478df047404ec6663" },
    };

    static NavCityAssetPackCheck()
    {
        EditorApplication.delayCall += Check;
    }

    static void Check()
    {
        if (SessionState.GetBool("NavCityAssetPackCheckDone", false)) return;
        SessionState.SetBool("NavCityAssetPackCheckDone", true);

        string missing = "";
        var urls = new System.Collections.Generic.List<string>();
        for (int i = 0; i < Packs.GetLength(0); i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(Packs[i, 2]);
            if (string.IsNullOrEmpty(path) || AssetDatabase.LoadMainAssetAtPath(path) == null)
            {
                missing += "\n- " + Packs[i, 0] + "\n  " + Packs[i, 1];
                urls.Add(Packs[i, 1]);
            }
        }
        if (missing.Length == 0) return;

        string msg = "This project needs these free Unity Asset Store packs, which are not included in the repository:\n"
            + missing
            + "\n\nImport them (Window > Package Manager > My Assets) BEFORE opening any scene. "
            + "Do not save a scene while they are missing, or its buildings will be lost.";
        Debug.LogError("[NavCity] Missing asset packs:" + missing);
        if (!EditorUtility.DisplayDialog("NavCity: asset packs missing", msg, "OK", "Open Asset Store pages"))
            foreach (string u in urls) Application.OpenURL(u);
    }
}
#endif
