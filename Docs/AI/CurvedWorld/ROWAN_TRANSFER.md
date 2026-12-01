# Curved World transfer for Rowan

Import the recipient editor's licensed Universal edition from Amazing Assets product 173251. In ACP the importer and its three pipeline archives are under Assets/Amazing Assets/Curved World/Installer. Use the recipient's existing URP and Input System packages. The gallery does not need the vendor example scenes, TextMesh Pro shader add-on, or another render pipeline.

## Selective transfer

| Use | ACP source |
| --- | --- |
| Playable reference | Assets/LunaWolf/CurvedWorldGallery/Curved World Gallery.unity |
| Static curved cliff, bridge and island scenery | Assets/LunaWolf/CurvedWorldGallery/Modules/Polyquest Curved Vista.prefab |
| Keep close gameplay geometry flat | Assets/LunaWolf/CurvedWorldGallery/Modules/Physical Walkway.prefab |
| Runtime bend and split-view example | Assets/LunaWolf/CurvedWorldGallery/GalleryController.cs |
| Optional world-to-visual object proxy | Assets/LunaWolf/CurvedWorldGallery/CurvedVisualAnchor.cs |
| Opaque retro URP shader and material examples | Assets/LunaWolf/CurvedWorldGallery/CurvedGallery.shader and Materials |
| Exact references | [Transfer closure](transfer.tsv) |

Copy selected studio-authored paths with their original .meta files. Resolve the licensed dependencies from their own archives by GUID. Preserve Rowan's installed Polyquest and other rendering packages. In the closure, the Polyquest scenery references five source prefabs and their shared Rocks and Cliffs FBX files. Reuse existing versions when their GUIDs match. ACP's authoring project has no need to duplicate those source assets.

## Rowan first

Start with **Classic Runner** as a distant horizon beyond precision jumps. Keep nearby surfaces and camera target in unbent space. Use **Little Planet** and **Cylindrical Tower** in miniature world vistas, magical chambers and transitions. For a truly walkable curved boss arena or planet, author the mesh, collision, local gravity/navigation and cameras in the same physical coordinates. Reserve dramatic spiral displacement for unreachable scenery or brief transitions. For an interactive visual marker, keep physical state on its root and attach CurvedVisualAnchor to a separately rendered child. Ensure all targeting shows where the physics ray will actually land.

## Other applications

- **Truck Sports: Party!** Use Classic Runner, Cylindrical Rolloff or Horizontal Spiral on skyline, scenery and beyond the competition lane. Keep sports contact geometry and scoring triggers stable for both players.
- **Figure 8 Bus Racing** Use Rolloff or Spiral Vertical for a spectacular distant track setting. Keep race lanes, traffic checks, collision and route physics in the authored geometry. Explain genuinely traversable loops through physical track builds.
- **Mall Sweet Mall** Keep shelf, walking, pickup and placement zones aligned. Bend an unreachable atrium backdrop, decorative corridor or chamber reveal.
- **Horror and experimental** Animate vertical spiral or twist around an unbent doorway and disable the effect before any precision interaction. Keep Twisted Spiral near the world origin.

The [technical report](README.md) describes shader pass order, culling, multiple cameras and scope limits. The [mode catalogue](bend-catalogue.csv) records shader families and runtime controls.

The [tracked transfer tree](Transfer) contains the same studio-authored scene, code, prefabs, materials and sidecars. Copy its Assets contents into a licensed project after restoring the vendor package. Keeping this copy outside Unity's imported Assets directory allows a clean documentation checkout to compile without the licensed shaders and C# assembly.
