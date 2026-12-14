// IronFront – Khata Damaged: automatischer Test-Setup (Phase 7)
// Menü: IronFront/Khata – Setup Import + Prefab + Testszene
//
// WICHTIG: Dieses Skript wurde auf einem VPS OHNE Unity-Editor geschrieben und
// NICHT in Unity ausgeführt. Es ist ein dokumentierter, bestmöglicher
// Ausgangspunkt – bitte beim ersten Lauf die Console prüfen.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ironfront.Khata
{
    public static class KhataTestSetup
    {
        const string Dir = "Assets/Ironfront/Khata";
        const string FbxPath = Dir + "/SM_IF_Khata_Damaged_v7.fbx";
        const string TexPath = Dir + "/T_B1_Albedo.png";
        const string MatDir = Dir + "/Materials";
        const string PrefabPath = Dir + "/PF_SM_IF_Khata_Damaged.prefab";
        const string ScenePath = Dir + "/Khata_TestScene.unity";

        // Slot-Reihenfolge wie im FBX (Blender-Export, v6.1-baked Stand)
        // smoothness/metallic angelehnt an Blender-Werte (Roughness 0.9 -> Smoothness 0.1),
        // Metall-Slot bewusst hochgezogen (mattes Metall), Glas dunkler/glatter.
        static readonly (string slot, float metallic, float smoothness)[] SlotTable =
        {
            ("MAT_B1_Mortar",       0.0f, 0.10f),
            ("MAT_B1_Plaster_Side", 0.0f, 0.10f),
            ("MAT_B1_Plaster",      0.0f, 0.10f),
            ("MAT_B1_Trim",         0.0f, 0.15f),
            ("MAT_B1_Void",         0.0f, 0.05f),
            ("MAT_B1_Glass",        0.0f, 0.40f),   // dunkles, trübes Glas
            ("MAT_B1_Wood",         0.0f, 0.15f),   // gealtertes Holz
            ("MAT_B1_Brick",        0.0f, 0.10f),
            ("MAT_B1_Metal",        0.60f, 0.30f),  // mattes Metall (Wellblech)
            ("MAT_B1_Tile",         0.0f, 0.20f),   // Terrakotta
        };

        [MenuItem("IronFront/Khata: Setup Import + Prefab + Testszene")]
        public static void Setup()
        {
            ConfigureFbxImporter();
            ConfigureTextureImporter();
            AssetDatabase.Refresh();

            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath);
            if (albedo == null) { Debug.LogError("[Khata] Albedo nicht gefunden: " + TexPath); return; }

            var mats = CreateMaterials(albedo);
            var go = InstantiatePreparedInstance(mats);
            if (go == null) return;

            AddBoxCollider(go);
            SavePrefab(go);
            CreateTestScene(go);
            AssetDatabase.SaveAssets();
            Debug.Log("[Khata] Setup abgeschlossen. Prefab: " + PrefabPath + " | Szene: " + ScenePath);
        }

        static void ConfigureFbxImporter()
        {
            var imp = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
            if (imp == null) { Debug.LogError("[Khata] ModelImporter nicht gefunden: " + FbxPath); return; }
            try { imp.globalScale = 1f; } catch (System.Exception e) { Debug.LogWarning("[Khata] globalScale nicht setzbar: " + e.Message); }
            try { imp.useFileScale = true; } catch (System.Exception e) { Debug.LogWarning("[Khata] useFileScale nicht verfuegbar in dieser Unity-Version: " + e.Message); }
            imp.meshCompression = ModelImporterMeshCompression.Off; // Qualitaet vor Groesse (Phase-7-Vorgabe)
            imp.isReadable = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.importAnimation = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.None; // Materialien machen wir selbst
            imp.SaveAndReimport();
            Debug.Log("[Khata] FBX-Importer konfiguriert (Scale 1, keine eingebetteten Materialien).");
        }

        static void ConfigureTextureImporter()
        {
            var imp = AssetImporter.GetAtPath(TexPath) as TextureImporter;
            if (imp == null) { Debug.LogError("[Khata] TextureImporter nicht gefunden: " + TexPath); return; }
            imp.textureType = TextureImporterType.Default;
            imp.sRGBTexture = true;                 // Albedo
            imp.mipmapEnabled = true;               // Mipmaps an
            imp.maxTextureSize = 2048;
            imp.anisoLevel = 4;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            Debug.Log("[Khata] Textur konfiguriert (2048, Mipmaps, sRGB).");
        }

        static Material CreateOrLoad(string name)
        {
            string path = MatDir + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogWarning("[Khata] URP Lit nicht gefunden – Fallback auf Standard-Shader.");
                shader = Shader.Find("Standard");
            }
            if (existing != null) { existing.shader = shader; return existing; }
            var m = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static Dictionary<string, Material> CreateMaterials(Texture2D albedo)
        {
            var dict = new Dictionary<string, Material>();
            foreach (var (slot, metallic, smoothness) in SlotTable)
            {
                var m = CreateOrLoad(slot);
                if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", albedo);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", albedo);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
                if (m.HasProperty("_Color")) m.SetColor("_Color", Color.white);
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
                if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 2f); // Backface Culling aktiv
                EditorUtility.SetDirty(m);
                dict[slot] = m;
                Debug.Log($"[Khata] Material {slot}: metallic={metallic}, smoothness={smoothness}");
            }
            return dict;
        }

        static GameObject InstantiatePreparedInstance(Dictionary<string, Material> mats)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            if (src == null) { Debug.LogError("[Khata] FBX nicht ladbar: " + FbxPath); return null; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src);
            if (go == null) go = Object.Instantiate(src);
            go.name = "SM_IF_Khata_Damaged";
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            var renderer = go.GetComponentInChildren<MeshRenderer>();
            if (renderer == null) { Debug.LogError("[Khata] Kein MeshRenderer im FBX gefunden."); return go; }

            var current = renderer.sharedMaterials;
            var ordered = new Material[current.Length];
            for (int i = 0; i < current.Length; i++)
            {
                string srcName = current[i] != null ? current[i].name : "";
                // FBX-Slotnamen ggf. mit Suffix wie " (Instance)" abgleichen
                string key = null;
                foreach (var slot in mats.Keys)
                    if (srcName.StartsWith(slot)) { key = slot; break; }
                if (key == null && i < SlotTable.Length) key = SlotTable[i].slot; // Fallback: Reihenfolge
                if (key != null) { ordered[i] = mats[key]; Debug.Log($"[Khata] Slot {i}: '{srcName}' -> {key}"); }
                else Debug.LogWarning($"[Khata] Slot {i}: '{srcName}' konnte keinem MAT_B1_* zugeordnet werden!");
            }
            renderer.sharedMaterials = ordered;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            return go;
        }

        static void AddBoxCollider(GameObject go)
        {
            var renderer = go.GetComponentInChildren<MeshRenderer>();
            var bc = go.GetComponent<BoxCollider>();
            if (bc == null) bc = go.AddComponent<BoxCollider>();
            if (renderer != null)
            {
                Bounds b = renderer.bounds; // Welt = lokal, da Transform auf Identity
                bc.center = go.transform.InverseTransformPoint(b.center);
                Vector3 size = b.size;
                bc.size = size;
                Debug.Log($"[Khata] BoxCollider: center={bc.center} size={bc.size}");
            }
        }

        static void SavePrefab(GameObject go)
        {
            PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            Object.DestroyImmediate(go);
            Debug.Log("[Khata] Prefab gespeichert: " + PrefabPath);
        }

        static void CreateTestScene(GameObject prefabSource)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Boden
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(10f, 1f, 10f);
            var gmat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            gmat.name = "MAT_TestGround";
            if (gmat.HasProperty("_BaseColor")) gmat.SetColor("_BaseColor", new Color(0.45f, 0.45f, 0.43f));
            if (gmat.HasProperty("_Color")) gmat.SetColor("_Color", new Color(0.45f, 0.45f, 0.43f));
            ground.GetComponent<MeshRenderer>().sharedMaterial = gmat;

            // Licht: neutral, mit Schatten
            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.96f, 0.90f);
            light.shadows = LightShadows.Soft;
            lightGO.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            // Prefab instanziieren (das in SavePrefab geloeschte GO neu laden)
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab != null)
            {
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                inst.transform.position = Vector3.zero;
            }

            // Kamera: 3/4-Ansicht, Front liegt bei -Z (Blender-Forward = FBX -Z nach Import: pruefen!)
            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.fieldOfView = 50f;
            cam.clearFlags = CameraClearFlags.Skybox;
            camGO.transform.position = new Vector3(12f, 6f, -14f);
            camGO.transform.LookAt(new Vector3(0f, 2.5f, 0f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("[Khata] Testszene gespeichert: " + ScenePath);
        }
    }
}
