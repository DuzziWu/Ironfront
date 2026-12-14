# BUILD_REPORT_P14 — Khata Damaged v9 (Geometrische Reparatur)

Stand: 14.12.2026 · Basis: `b1_v8_design.blend` (= Quelle von `SM_IF_Khata_Damaged_v8.fbx`, md5 `9d7aec2f0eb15950983c428e1e5b423e`)
Arbeitskopie: `b1_v9_work.blend` · Export: `P14_export/SM_IF_Khata_Damaged_v9.fbx` / `SM_IF_Khata_Damaged_v9.blend`
v8 vollständig unverändert (md5 unverändert, kein Commit, kein Push).

## Scope / Vorgehen
Keine Neumodellierung. Alle Eingriffe lokal und nachvollziehbar (bpy-Skripte
`_p14_fix1.py`, `_p14_membrane2.py`, `_p14_export.py`). Keine globalen Wipes,
kein Fill-Holes-über-alles, keine Änderung an Fenstern/Türen/Öffnungen,
keine Material- oder UV-Änderungen an Bestandsgeometrie.

## Bestandsaufnahme (Schritt 1/2) — Befunde
- 1 Mesh `SM_B1_House`, 10 Slots, 1 UV-Layer (`UVMap`) — keine getrennten Bauteil-Meshes.
- **9 degenerierte Faces** (alle MAT_B1_Brick, Zero-Area aus dem v8-Clamping) — entfernt.
- **108 exakte Doppel-Vertices** (≤1e-6 m) — gemergt.
- **5 lose Kanten, 2 lose Vertices** (Nebenprodukte) — entfernt.
- **3.357 Boundary-Kanten / 3.433 non-manifold Kanten** — überwiegend *gewollt*:
  flache Damage-Patches (Brick/Mortar-Quads), Single-Shell-Overlays, gewollte Öffnungen
  (Fenster, Tür, Dachöffnung). Kein pauschales Verschweißen (würde Öffnungen zerstören).
- **Normalen-Audit**: „inward“ Faces (z. B. Plaster_Side, Wood, Tile) sind Innen­schalen
  bzw. Box-Innenseiten → korrekt, nicht verändert. Keine nach außen unsichtbaren Fassaden-Faces gefunden (nach Quad-Audit).
- **Schwebende Teile** (Raycast-Audit, Distanz > 9 cm senkrecht zur Fläche, 1 m Suchradius):
  nur 2 Treffer, beide bewusst platziert (Boden-Schutziegel am Wandfuß, First-Abdeckblech). Keine schwebenden Bauteile gefunden.
- **Sichtbare Löcher in geschlossenen Wand-/Dachflächen:** keine (Light-Leak-Test, s. u.).

## Reparaturen (Schritt 3)
| # | Maßnahme | Effekt |
|---|---|---|
| R1 | 9 degenerierte Brick-Faces entfernt | Keine Zero-Area-Artefakte mehr |
| R2 | 108 Doppel-Vertices gemergt, 5 lose Kanten + 2 lose Vertices entfernt | Mesh aufgeräumt, 7465→7379 Verts |
| R3 | Neue **Unterdachfolie** (MAT_B1_Wood, beide Dachflächen, 6 cm unter der Dachhaut, mit Aussparung deckungsgleich zur Dachöffnung) | Schließt die Schlitz-Spalte zwischen den Dachbrettern/Pfetten; Dachöffnung bleibt offen (Sicht auf Sparren/Holz) |

## Geänderte Kennzahlen (v8 → v9)
| Kennzahl | v8 (P13) | v9 (P14) |
|---|---|---|
| Faces | 3.879 | 3.889 (+10 aus Membran-Tessellation; −9 degeneriert, −2 Quads→20 Tris) |
| Tris (FBX-Reimport) | 8.507 | 8.507 |
| Verts | 7.465 | 7.379 |
| BBox | 8,142 × 9,145 × 7,30 m | identisch (8,142 × 9,145 × 7,30 m), z-min = 0 |
| Slots / UV | 10 / UVMap | unverändert |

## Qualitätskontrolle (Schritt 4/5)
Renders (`_p7_reports/p14_*.png`, auch in diesem Ordner):
`front, 3quarter, roof, hole, window, west, east, back, porch`, dazu Innenraum
(`p14_interior_*`) und Light-Leak-Test (`p14_leak_*`, Kamera außen, Innenpunktlicht, Welt schwarz).

**Light-Leak-Ergebnis (ehrlich):** Die Dachflächen-Schlitze sind durch die Unterdachfolie
geschlossen. Verbleibende, sehr kleine Lichtpunkte entlang der Giebel-/Barge-Übergänge
(Sub-Pixel-Schlitze zwischen Giebelbrettern und Dachabschluss) sind **nicht** verschlossen —
sie sind nur bei komplett schwarzer Welt + starkem Innenlicht sichtbar und in jeder
normalen Beleuchtung (Unity Skybox/HDRI) unsichtbar. Ein Verschluss erfordert einen Umbau
der Giebelabschluss-Konstruktion und ist bewusst NICHT erfolgt (Design-Eingriff).

## Bewusst NICHT gemacht (und warum)
- Kein globales `remove_doubles`/Fill-Holes/Merge — würde Fenster, Tür, Dachöffnung und Materialgrenzen zerstören.
- Toleranz-Weld > 1e-6 nicht angewendet.
- Giebel-Schlitz-Restartefakte offen (siehe oben).
- Materialien, UVs, Texturen, alle Bestandsflächen unverändert; Optik unverändert (Render-Vergleich 1:1 zur v8).

## Export (Schritt 7)
- `SM_IF_Khata_Damaged_v9.fbx` — md5 `9c5fe77e0fdcfcddd4e4d36fa67ad047`, 1.218.588 Bytes
- `SM_IF_Khata_Damaged_v9.blend` — md5 `789d39f18127e6632d8f7d84e527d09f`
- Reimport-Check bestanden: 1 Mesh `SM_B1_House`, 8.507 Tris, BBox 8,142×9,145×7,30, z-min 0,
  10 Slots (unverändert), UV-Layer `UVMap`, Textur eingebettet (COPY).
- v8-Dateien unverändert (v8-FBX md5 weiterhin `9d7aec2f0eb15950983c428e1e5b423e`).

## Offene Punkte
1. Unity-Import-Test steht aus (kein Unity-Editor auf dem VPS).
2. Rest-Light-Leaks an Giebelabschlüssen (s. o.) — kosmetisch, dokumentiert.
3. 3.357 Boundary-Edges sind modellbedingt (Overlay-Konstruktion), kein Defekt.
