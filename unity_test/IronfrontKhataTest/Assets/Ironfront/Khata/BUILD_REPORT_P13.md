# BUILD_REPORT_P13 — Khata Damaged v8, Phase 13 (Design-Finalisierung)

Stand: 14.12.2026 · Quelle: `b1_v8_final.blend` → `b1_v8_design.blend`
Export: `output/SM_IF_Khata_Damaged_v8.fbx` (ersetzt den Pre-P13-Stand;
Backup: `output/SM_IF_Khata_Damaged_v8_pre_design_backup.fbx`, unverändert erhalten)
Unity-Repo-Kopie: `SM_IF_Khata_Damaged_v8.fbx` (md5 `9d7aec2f0eb15950983c428e1e5b423e`)

Vorstufe: BUILD_REPORT_PHASE8.md (Korrekturen F1–F6 / C1–C…). Dieser Report deckt nur die
P13-Designanpassungen ab.

---

## 1. Die drei Designanpassungen

### D1 — Seitenwände: Putzschäden mit freigelegtem Ziegel
- 3 neue, unregelmäßige Bruch-Patches (Zackenpolygon, Mörtel-Untergrund 3 cm vor der Wand,
  Ziegel 1,8 cm vor der Wand, Ziegelverband mit ~14 % fehlenden Ziegeln, leichter Jitter):
  - Westwand: u[−2,55…−1,35], z[0,42…1,30] (Seed 71, Scale 0,85)
  - Westwand: u[0,95…2,05], z[1,15…2,05] (Seed 72, Scale 0,70)
  - Ostwand: u[2,05…2,95], z[0,35…1,05] (Seed 73, Scale 0,70)
- UVs der neuen Faces auf referenzierte Atlas-Zellen (Mortar/Brick) gemappt — kein New-Material,
  keine neuen Slots.

### D2 — Dachöffnung: lesbarer Holz-Innenraum statt schwarzer Fläche
- Die zwei schwarzen Deckplatten (f2343/f2344) wurden zu **Holz (Dielen-Untersicht)** umgewidmet,
  UVs neu gemappt.
- **Sparren** im Spalt zwischen Deck und Dachhaut ergänzt (schräge Boxen entlang der Dachneigung).
- **Drei lose Bretter** liegen schräg auf den Sparren.
- Ergebnis: dunkler, aber erkennbarer Holz-Innenraum.

### D3 — Porch-Knagge: sauberer Abschluss
- Alte, außenstehende Streben entfernt (12 Faces; nur Streben-Vertices im schmalen Fenster,
  Balken-/Dachbrettflächen bleiben).
- Ersetzt durch **2 Holzkonsolen** (links/rechts am Eingangsvordach): senkrechte Kante am
  Pfosten, Oberkante bündig am Balken, Hypotenuse dazwischen — kein freier Abschluss.
  Nach dem ersten Render vergrößert/vorgezogen (10:45).
- Verbindung zum Pfosten bleibt erhalten.

## 2. Technische Kennzahlen (Export aus `b1_v8_design.blend`)

| Kennzahl | Wert |
|---|---|
| Dreiecke | 8.507 |
| Faces | 3.879 |
| Vertices | 7.465 |
| Bounding Box | 8,142 × 9,145 × 7,30 m, Basis z = 0 |
| Material-Slots | 10 (`MAT_B1_Mortar … MAT_B1_Tile`, unverändert) |
| UV-Layer | `UVMap` (1 Layer) |
| FBX-Größe | 1.218.028 Bytes (md5 `9d7aec2f0eb15950983c428e1e5b423e`) |
| Reimport-Check | OK — 8.507 Tris, 10 Slots, `UVMap` vorhanden, Textur eingebettet |
| Quell-Blend | `b1_v8_design.blend` (md5 `0b3aa1bbc579dc751dc6d9846fcc51b6`, 14.12. 10:45) |

Hinweis: P8-Stand war 8.221 Tris / 6.959 Verts → +286 Tris / +506 Verts durch P13
(Schadens-Patches, Sparren, Bretter, Konsolen).

## 3. Renderings (P13)
`blender-models/buildings/b1_khata/_p7_reports/`:
`p13_front.png`, `p13_3quarter.png`, `p13_roof.png`, `p13_hole.png`, `p13_window.png`,
`p13_west.png`, `p13_east.png`, `p13_porch.png`
(Zusätzlich Detail-/Arbeitsrenderings: `p13_corbel.png`, `p13_corbel_r.png`,
`p13_hole_floor.png`, `p13_hole_plaster.png`, `p13_hole_trim.png`.)

## 4. Bekannte Einschränkungen
- Kein Unity-Editor auf dem Build-VPS → Import/Prefab/Testszene nur statisch geprüft.
- Keine Normal-/Roughness-/Metallic-Maps; Materialien bewusst einfach.
- FBX-Achsen: Blender→FBX ohne Achsenkorrektur; ggf. Rotation im Prefab, nicht im FBX.

## 5. Nicht angetastet
- `b1_v8_final.blend`, `b1_v8_fixed.blend`, `b1_v8_work.blend`, `*_pre_design*`-Backups,
  alle älteren FBX (v7 und früher) sowie sämtliche Renderings — nichts gelöscht/überschrieben.
- `SM_IF_Khata_Damaged_v7.fbx` bleibt unverändert.
