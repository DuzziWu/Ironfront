# IronFront – Khata Testprojekt (Phase 14)

Testprojekt für den Unity-Import von `SM_IF_Khata_Damaged_v9.fbx` (P14-Stand, geometrisch repariert).
Erstellt am 2026-12-14 auf einem Headless-Linux-VPS **ohne Unity-Editor**.

## WICHTIG – ehrlicher Status
Dieses Projekt wurde **nicht in Unity geöffnet oder getestet**. Es enthält:
- den FBX + die Albedo-Textur (Kopie aus `output/`),
- ein Editor-Skript (`Editor/KhataTestSetup.cs`), das beim Aufruf über
  **Menü → IronFront → „Khata: Setup Import + Prefab + Testszene“** alles einrichtet,
- **keine** erstellten .mat-/.prefab-/.unity-Dateien (die kann nur Unity selbst erzeugen).

Alle „Unity-geprüften“ Aussagen in den Reports beziehen sich daher auf
**statische Analyse + Blender-Headless-Prüfung**, nicht auf einen Unity-Lauf.

## Schritte in Unity (2022.3 LTS, URP)
1. Dieses Projekt in Unity Hub öffnen (Projektordner `IronfrontKhataTest`).
   URP-Paket ist in `Packages/manifest.json` eingetragen (14.0.11 für 2022.3).
   Falls die installierte Unity-Version älter/neuer ist: Version in ProjectVersion.txt
   anpassen lassen, Unity löst das beim Öffnen selbst.
2. Warten bis Import fertig. Console auf Fehler prüfen.
3. Menü **IronFront → Khata: Setup Import + Prefab + Testszene** ausführen.
   Das Skript:
   - FBX-Importer: Scale 1, File Scale an, Mesh-Kompression Aus, keine Cams/Lights/Animationen,
     keine eingebetteten Materialien,
   - Textur: 2048er, Mipmaps an, sRGB, aniso 4,
   - erstellt 10 Materialien (`MAT_B1_*`, URP Lit, Fallback Standard) mit Albedo + Slot-Werten
     (siehe Materialübersicht im Report),
   - hängt sie per Slot-Name/Reihenfolge an den Renderer,
   - fügt eine einfache **BoxCollider**-Hülle hinzu (kein Per-Detail-Collider),
   - speichert `PF_SM_IF_Khata_Damaged.prefab`,
   - baut eine Testszene `Khata_TestScene.unity` (Boden, Directional Light mit weichen Schatten,
     Kamera in 3/4-Ansicht, ~(-Z vorne)).
4. Prüfen: Front / Seite / 3/4-Ansicht, Schatten, Nahaufnahmen. Mobile-Test über
   **Build Profiles → Android** + Profiler (Draw Calls, Tris, Texturspeicher).
5. Falls die Front nicht bei -Z liegt: Modell in der Szene um 180° drehen (nicht im FBX ändern!).

## Erwartungswerte (aus Blender/FBX-Analyse, P14)
- 1 Mesh, **8.507 Dreiecke**, 7.379 Vertices, 1 UV-Layer (`UVMap`)
- Bounding Box: X 8,142 m × Y 9,145 m × Z 7,30 m, Basis bei Z = 0
- Details siehe `BUILD_REPORT_P14.md` (Vorgänger: `BUILD_REPORT_P13.md`, `BUILD_REPORT_PHASE8.md`).
Renderings: `P14_Renderings/`; Blender-Quelle: `Source/SM_IF_Khata_Damaged_v9.blend`
- Origin (0,0,0), Scale 1, Rotation 0
- 10 Material-Slots (alle mit derselben 2048²-Atlas-Albedo `T_B1_Albedo.png`)

## Bekannte Einschränkungen
- Keine Normal-/Roughness-/Metallic-Maps vorhanden – Materialien sind bewusst einfach.
- URP-Test steht aus (kein Editor auf dem Build-VPS).
- FBX-Achsen: Blender→FBX-Export ohne Achsenkorrektur; in Unity kann das Modell ggf.
  90°/180° gedreht stehen → prüfen und im Prefab korrigieren (Rotations-Y), nicht im FBX.
