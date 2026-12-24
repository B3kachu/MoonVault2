using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using System.IO;
using System.Linq;

public class VaultSpriteImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Art/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.mipmapEnabled = false;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.npotScale = TextureImporterNPOTScale.None;
        t.alphaIsTransparency = true;
        var settings = new TextureImporterSettings();
        t.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        t.SetTextureSettings(settings);
    }
}

public static class VaultSetup
{
    const string ScenePath = "Assets/Scenes/MoonVault.unity";
    const string Art = "Assets/Resources/Art/";

    [InitializeOnLoadMethod]
    static void Schedule() { EditorApplication.delayCall += Prepare; }

    [MenuItem("Moon Vault/Prepare project")]
    public static void Prepare()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
        EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;
        if (!AssetDatabase.IsValidFolder("Assets/Atlases")) AssetDatabase.CreateFolder("Assets", "Atlases");
        foreach (string group in new[] {"World", "Actors", "Loot"}) {
            string folder = Art + group;
            foreach (string file in Directory.GetFiles(folder, "*.png")) {
                string path = file.Replace('\\','/');
                var tex = (TextureImporter)AssetImporter.GetAtPath(path);
                if (tex.textureType != TextureImporterType.Sprite || tex.filterMode != FilterMode.Point ||
                    tex.spriteImportMode != SpriteImportMode.Single)
                    tex.SaveAndReimport();
                if (!AssetDatabase.LoadAssetAtPath<Sprite>(path))
                    throw new System.Exception("Sprite import failed: " + path);
            }

            string atlasPath = "Assets/Atlases/Vault" + group + ".spriteatlasv2";
            if (!File.Exists(atlasPath)) {
                var atlas = new SpriteAtlasAsset();
                atlas.Add(new Object[] { AssetDatabase.LoadMainAssetAtPath(folder) });
                SpriteAtlasAsset.Save(atlas, atlasPath);
                AssetDatabase.ImportAsset(atlasPath, ImportAssetOptions.ForceSynchronousImport);
                var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(atlasPath);
                importer.includeInBuild = true;
                var pack = importer.packingSettings;
                pack.enableRotation = false;
                pack.enableTightPacking = false;
                importer.packingSettings = pack;
                var texture = importer.textureSettings;
                texture.filterMode = FilterMode.Point;
                texture.generateMipMaps = false;
                importer.textureSettings = texture;
                importer.SaveAndReimport();
            }
        }
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(active.path) && !active.isDirty && !Application.isBatchMode)
            EditorSceneManager.OpenScene(ScenePath);
        if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath && s.enabled))
            EditorBuildSettings.scenes = new[] {new EditorBuildSettingsScene(ScenePath, true)};
    }

    [MenuItem("Moon Vault/Build Web")]
    public static void BuildWeb()
    {
        Prepare();
        VaultPrefabs.Create();
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL) {
            Debug.LogError("Select Web in File > Build Profiles and click Switch Platform first.");
            return;
        }
        PlayerSettings.defaultWebScreenWidth = 1440;
        PlayerSettings.defaultWebScreenHeight = 810;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var report = BuildPipeline.BuildPlayer(new[] {ScenePath}, "Builds/Web", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Web build failed");
        Debug.Log("Web build ready: Builds/Web");
    }
}

