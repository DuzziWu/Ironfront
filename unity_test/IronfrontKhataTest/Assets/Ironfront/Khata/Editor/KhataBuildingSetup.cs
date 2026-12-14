// IronFront – Khata Damaged v8: Prefab-Builder für das Spielprojekt
// Menü: IronFront/Khata – Prefab für Assets/_Project/Environment/Buildings/Khata bauen
//
// ZIEL-ORDNER (im echten Projekt): Assets/_Project/Environment/Buildings/Khata/
//   -> Pfad unten anpassen, falls abweichend.
//
// Voraussetzungen:
//   - SM_IF_Khata_Damaged_v8.fbx  (neues Modell, v7 nicht überschrieben)
//   - T_B1_Albedo.png             (Atlas 2048, optional – Textur steckt auch im FBX)
//
// Der Editor ist auf dem Build-VPS nicht verfügbar -> Skript ist geschrieben, aber
// NICHT in Unity ausgeführt. Bitte beim ersten Lauf die Console prüfen.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ironfront.Khata
{
    public static class KhataBuildingSetup
    {
        // ---- Pfade (an das Zielprojekt anpassen) --------------------------------
        public const string SourceDir   = "Assets/Ironfront/Khata";                        // Quelle (FBX + PNG)
        public const string TargetDir   = "Assets/_Project/Environment/Buildings/Khata";  // Ziel im Spielprojekt
        public const string FbxName     = "SM_IF_Khata_Damaged_v8.fbx";
        public const string TexName     = "T_B1_Albedo.png";
        public const string MaterialDir = TargetDir + "/Materials";
        public const string PrefabPath  = TargetDir + "/SM_IF_Khata_Damaged_v8.prefab";

        // Slot-Reihenfolge des FBX (unveraendert zu v7):
        // 0 Mortar, 1 Plaster_Side, 2 Plaster, 3 Trim, 4 Void, 5 Glass,
        // 6 Wood, 7 Brick, 8 Metal, 9 Tile
        // Glass ist in v8 KEIN Atlas-Slot mehr (im Blender flaches Schieferblau),
        // darum bekommt es ein eigenes Material ohne Textur.
        struct SlotSpec
        {
            public string name;
            public float metallic;
            public float smoothness;
            public bool useAtlas;
            public Color color;
        }

        static readonly SlotSpec[] Slots =
        {
            new SlotSpec { name = "MAT_B1_Mortar",       metallic = 0.00f, smoothness = 0.10f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Plaster_Side", metallic = 0.00f, smoothness = 0.10f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Plaster",      metallic = 0.00f, smoothness = 0.10f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Trim",         metallic = 0.00f, smoothness = 0.15f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Void",         metallic = 0.00f, smoothness = 0.05f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Glass",        metallic = 0.15f, smoothness = 0.65f, useAtlas = false, color = new Color(0.26f, 0.30f, 0.36f) },
            new SlotSpec { name = "MAT_B1_Wood",         metallic = 0.00f, smoothness = 0.15f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Brick",        metallic = 0.00f, smoothness = 0.10f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Metal",        metallic = 0.60f, smoothness = 0.30f, useAtlas = true  },
            new SlotSpec { name = "MAT_B1_Tile",         metallic = 0.00f, smoothness = 0.20f, useAtlas = true  },
        };

        [MenuItem("IronFront/Khata: Prefab fuer _Project bauen")]
        public static void BuildPrefab()
        {
            EnsureFolder(TargetDir);
            EnsureFolder(MaterialDir);

            string fbxPath = FindAsset(FbxName);
            if (fbxPath == null) { Debug.LogError("[Khata] FBX nicht gefunden: " + FbxName + " in " + SourceDir); return; }

            ConfigureFbxImporter(fbxPath);
            AssetDatabase.Refresh();

            Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(FindAsset(TexName) ?? "");
            if (albedo == null) Debug.LogWarning("[Khata] Kein Atlas-PNG gefunden – Materialien bleiben weiss/flat.");

            var mats = CreateMaterials(albedo);
            var go = InstantiateInstance(fbxPath, mats);
            if (go == null) return;

            AddCollider(go);
            PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            Object.DestroyImmediate(go);
            AssetDatabase.SaveAssets();
            Debug.Log("[Khata] Prefab fertig: " + PrefabPath);
        }

        [MenuItem("IronFront/Khata: Prefab + Testszene")]
        public static void BuildPrefabAndScene()
        {
            BuildPrefab();
            string scenePath = TargetDir + "/Khata_Preview.unity";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGO.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab != null) PrefabUtility.InstantiatePrefab(prefab);

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.fieldOfView = 50f;
            camGO.transform.position = new Vector3(12f, -14f, 6f);
            camGO.transform.LookAt(new Vector3(0f, 2.5f, 0f));

            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log("[Khata] Testszene: " + scenePath);
        }

        // ----------------------------------------------------------------------
        static string FindAsset(string fileName)
        {
            foreach (var guid in AssetDatabase.FindAssets(fileName))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(p) == fileName) return p;
            }
            return null;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        static void ConfigureFbxImporter(string path)
        {
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) return;
            imp.globalScale = 1f;                       // FBX ist in Metern gebaut
            imp.useFileScale = true;
            imp.meshCompression = ModelImporterMeshCompression.Off;
            imp.isReadable = false;                    // spart RAM auf Mobile
            imp.importCameras = false;
            imp.importLights = false;
            imp.importAnimation = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.None; // Materialien selbst anlegen
            imp.SaveAndReimport();
        }

        static Material CreateOrLoad(string name)
        {
            string path = MaterialDir + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (existing != null) { existing.shader = shader; return existing; }
            var m = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static Dictionary<string, Material> CreateMaterials(Texture2D albedo)
        {
            var dict = new Dictionary<string, Material>();
            foreach (var s in Slots)
            {
                var m = CreateOrLoad(s.name);
                if (s.useAtlas && albedo != null)
                {
                    if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", albedo);
                    if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", albedo);
                }
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", s.useAtlas ? Color.white : s.color);
                if (m.HasProperty("_Color")) m.SetColor("_Color", s.useAtlas ? Color.white : s.color);
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", s.metallic);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", s.smoothness);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", s.smoothness);
                if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 2f); // Backface Culling
                EditorUtility.SetDirty(m);
                dict[s.name] = m;
            }
            return dict;
        }

        static GameObject InstantiateInstance(string fbxPath, Dictionary<string, Material> mats)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (src == null) { Debug.LogError("[Khata] FBX nicht ladbar: " + fbxPath); return null; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(src);
            if (go == null) go = Object.Instantiate(src);
            go.name = "SM_IF_Khata_Damaged_v8";
            go.transform.position = Vector3.zero;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            var renderer = go.GetComponentInChildren<MeshRenderer>();
            if (renderer == null) { Debug.LogError("[Khata] Kein MeshRenderer im FBX."); return go; }

            var current = renderer.sharedMaterials;
            var ordered = new Material[current.Length];
            for (int i = 0; i < current.Length; i++)
            {
                string srcName = current[i] != null ? current[i].name : "";
                string key = null;
                foreach (var s in Slots)
                    if (srcName.StartsWith(s.name)) { key = s.name; break; }
                if (key == null && i < Slots.Length) key = Slots[i].name; // Reihenfolge-Fallback
                if (key != null) ordered[i] = mats[key];
                else Debug.LogWarning("[Khata] Slot " + i + " ('" + srcName + "') nicht zuordenbar.");
            }
            renderer.sharedMaterials = ordered;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderer.receiveShadows = true;
            return go;
        }

        static void AddCollider(GameObject go)
        {
            var renderer = go.GetComponentInChildren<MeshRenderer>();
            var bc = go.GetComponent<BoxCollider>();
            if (bc == null) bc = go.AddComponent<BoxCollider>();
            if (renderer != null)
            {
                Bounds b = renderer.bounds;
                bc.center = go.transform.InverseTransformPoint(b.center);
                bc.size = b.size;
            }
        }
    }
}
