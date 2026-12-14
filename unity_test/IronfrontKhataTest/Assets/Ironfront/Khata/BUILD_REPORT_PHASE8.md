# BUILD_REPORT_PHASE8 — Khata Damaged v8 (Korrektur nach Unity-Import)

Stand: 14.12.2026 · Quelle: `b1_v6_1_fixed_baked.blend` (v7-Stand) → `b1_v8_final.blend`
Export: `output/SM_IF_Khata_Damaged_v8.fbx` (v7 unverändert erhalten)

---

## 1. Ausgangslage — Analyse der 4 Prüf-Renderings

| Rendering | Befund |
|---|---|
| `p10_front` | **Zwei schwarze „Flügel"** an beiden Seiten des Firstes, die aus der Dach-Silhouette hinausragen. Giebel geschlossen, Dachluke vorhanden, Fenster schwarz. |
| `p10_3quarter` | Dachfläche zur Hälfte ohne Ziegel (nur heller Putz-Untergrund), große schwarze Öffnung im Dach, Wandflächen mit losen Ziegel-Patches, Fenster schwarz. |
| `p10_roof` | **Große schwarze Platte (17,2 m²)**, horizontal bei z = 5,15 m, durchstößt die Dachhaut beidseits des Firstes und liegt als „schwebende Platte" über dem Dach. |
| `p10_window` | Fensterscheibe komplett schwarz (kein Atlas-Farbwert, keine Innenraumtiefe), kein lesbarer Rahmenkontrast. |

## 2. Fehlerursachen (gemessen, nicht geraten)

| # | Fehler | Ursache | Beweis |
|---|---|---|---|
| F1 | Schwarze „Flügel" links/rechts am First | **Eigener Fehler aus dem v8-Zwischenstand:** horizontale Okkluder-Platte (17,22 m², `MAT_B1_Void`, z = 5,15 m, x −1,9…2,3) durchstößt die Dachhaut, weil sie horizontal statt dachparallel liegt. | Face-Dump: `f3789 a=17.22 c=(0.20,-0.55,5.15) n=(0,0,1)` |
| F2 | Blechtafeln schweben sichtbar über dem Dach | Lose Wellblechtafeln lagen 4–7 cm über der Dachfläche, dadurch sichtbare Sockel und Silhouettenüberstand. | Ray-Cast-Map: „V"-Raster über dem Dach |
| F3 | Ziegel stehen aus der Wand heraus | 89 Ziegel-Faces lagen außerhalb der Wandebenen (x > 3,47 m / y > 3,23 m). | `_p11_brick.py`: 89 Treffer |
| F4 | Fenster/Tür pechschwarz | Glas-Faces samplingten eine schwarze Atlas-Zelle; hinter den Öffnungen lag keinerlei Geometrie (Void = schwarzes Nichts). | `_p11_uv.py` / `_p11_open.py` |
| F5 | Vertikale Vertices unter z = 0 | 16 Vertices der neuen Backing-Platten lagen bei z = −0,015 m (Boden-Durchdringung). | `_p10_zmin.py` |
| F6 | Neue Faces ohne UV | Backing-Platten aus Phase 8 hatten keine UV-Koordinaten → willkürliches Atlas-Sampling. | 17 Faces mit (0,0)-UV |

**Geprüft und NICHT defekt** (bewusst unverändert gelassen):
- Giebel ist geschlossen (Plaster-Dreieck 9,83 m² bei y = ±3,20 m, Holz-Fachwerk vorhanden) → Beschwerde „fehlende Wandflächen im Giebel" ist in v7 bereits behoben.
- Dachöffnung mit Sparren (gewolltes Schadens-Motiv), schwarze Unterlage = „Loch", kein Fehler.
- Eingangsüberdachung: Pfosten, Riegel, Kopfstühle, Knaggen (f2677–f2687) und Geländer sind geometrisch verbunden; kein Bauteil ohne Kontakt.
- Kein Durchscheinen einseitiger Flächen (Backface-Culling-Diagnose `p8d_*`: kein Magenta-Durchschein).

## 3. Durchgeführte Korrekturen (Geometrie, nicht nur Rendering)

| ID | Korrektur | Umsetzung | Effekt |
|---|---|---|---|
| C1 | Okkluder-Platte entfernt | Face `f3789` (17,22 m²) gelöscht, lose Vertices entfernt | „Flügel" komplett weg; Dachsilhouette sauber |
| C2 | Lose Blechtafeln abgesenkt | 222 Faces in 19 Inseln um 0,04 m entlang −Z verschoben (bleiben dachparallel) | Tafeln liegen auf dem Dach, kein Sockel, kein Silhouettenüberstand |
| C3 | Ziegel in die Wandhülle zurückgezogen | 876 von 2.592 Ziegel-Vertices auf \|x\| ≤ 3,468 m, \|y\| ≤ 3,228 m, z ≥ 0,03 m geklemmt | Keine Ziegel stehen mehr aus der Fassade |
| C4 | Tür-/Fenster-Innenraum ergänzt | 3 neue Quads (6 Tris): Tür-Backing y = −2,55 (Holz), Fenster-Backing Fassade y = −2,60 (Putz), Fenster-Backing Ostwand x = 2,85 (Putz) | Tür/Fenster zeigen Innenraumtiefe statt schwarzem Loch |
| C5 | Glasmaterial korrigiert | `MAT_B1_Glass`: Atlas-Textur entfernt, flaches Schieferblau (linear 0,055/0,075/0,10), Roughness 0,35, Metallic 0,15 | Fenster lesbar, kein Schwarzloch mehr |
| C6 | Boden-Durchdringung beseitigt | 16 Vertices mit z < 0 auf z = 0 geklemmt | Sockel liegt exakt auf dem Boden |
| C7 | UV-Reparatur | 16 neue Faces auf schwarze Atlaszelle (0,004 / 0,004) gepinnt, 3 Innenraum-Quads mit UV-Vorlage des nächstgelegenen Holzteils | Kein willkürliches Atlas-Sampling |

**Nicht verändert** (bewusst): Materialslot-Reihenfolge, Slot-Anzahl, Atlas `T_B1_Albedo.png`, alle bestehenden Bauteil-Geometrien, Proportionen, Dach-/Giebel-/Mauerwerks-Design.

## 4. Zahlen (Vorher → Nachher)

| Kennzahl | v7 | v8 |
|---|---|---|
| Dreiecke | 8.221 | **8.325** (+104) |
| Faces | 3.773 | 3.792 (+19) |
| Vertices | 6.959 | 7.101 |
| Bounding Box (m) | 8,142 × 9,145 × 7,27 | 8,142 × 9,145 × 7,300 |
| z-min | 0,0 | 0,0 |
| Material-Slots | 10 | 10 (unverändert, gleiche Reihenfolge) |
| UV-Layer | UVMap | UVMap |
| FBX-Größe | 1.210.316 B | 1.211.708 B |

Verifikation FBX-Reimport (Blender, frische Szene): 1 Objekt `SM_B1_House`, 8.325 Tris, 10 Materialien, UVMap vorhanden, BBox identisch, z-min = 0.

## 5. Prüf-Renderings nach der Korrektur

`p12_front` · `p12_3quarter` · `p12_roof` · `p12_window` · `p12_side` · `p12_porch`
(alle 1280 × 800, Cycles CPU, 14.12.2026 10:2x, aus `b1_v8_final.blend`)

Ergebnis: keine schwebenden Teile am First, keine schwarze Platte auf dem Dach, Giebel geschlossen, Fenster/Tür mit Tiefe, Ziegel an der Wand, Überdachung ohne Lücken.

## 6. Offen (bewusst nicht im Alleingang entschieden)

1. **Unity-Verifikation** — auf diesem Build-VPS gibt es keinen Unity-Editor. Import, Material-Zuordnung, Prefab, Collider und Profiler sind ungetestet.
2. **Leere Seitenwände** (Beschwerde „große, sehr leere Seitenwandflächen"): die West-/Ostwand ist eine 16,5-m²-Putzfläche mit nur zwei Ziegel-Patches. Eine Aufbesserung (vertikale Schalungsbretter, Fenster, Streben) ist ein **Designentscheid** — bitte eine Variante wählen, dann setze ich sie um.
3. **Dachöffnung** bleibt schwarz (Loch mit Sparren) — Schadens-Motiv, auf Wunsch mit hellerem Holz-Untergrund.
4. Achsenausrichtung Unity (Blender +Y = Unity +Z) und Prefab-Rotation im echten Projekt prüfen.
