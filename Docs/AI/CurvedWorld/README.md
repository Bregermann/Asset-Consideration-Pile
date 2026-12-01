# Curved World for Luna Wolf Studios

Curved World is Amazing Assets product 173251. The signed-in Unity account returned a standalone entitlement and did not return the Amazing Shaders Bundle entitlement for product 196761. The authenticated download was version **2026.1** for Unity 6000.3.0f1. All three pipeline installers were retained in ACP. The active import is the Universal edition, its original examples, and its optional TextMesh Pro integration. Built-in and HDRP installers remain nested packages. No purchases were made. [Product](https://assetstore.unity.com/packages/vfx/shaders/curved-world-173251) · [Bundle](https://assetstore.unity.com/packages/vfx/shaders/amazing-shaders-bundle-196761)

## Install and dependencies

- Licensed source root is **Assets/Amazing Assets/Curved World**. Its render implementation is under Shaders/Universal and its generic transform include is Shaders/Core/CurvedWorldTransform.cginc. The optional TMP shaders use ACP's existing Unity UI/TMP distribution.
- The vendor stages pipeline-specific installers and separate demonstrations beneath its own folder. Preserve the original .meta sidecars. The outer installer and Universal edition ship different GUIDs for their shared root folder. ACP retains the outer root GUID and both full archives.
- ACP declares Unity 6000.3.6f1 and URP 17.3.0. The transfer target must import the licensed package matching its editor and render pipeline. The vendor lists 6000.3 and 6000.6 in its current matrix. The studio validation was done in the installed 6000.4.10f1 editor with URP 17.4.0. [Installation and pipeline matrix](https://amazing-assets.gitbook.io/curved-world/compatibility-and-installation.md)

## Modes and controls

[bend-catalogue.csv](bend-catalogue.csv) enumerates all 31 vendor axis/side variants. The gallery uses one compiled keyword and controller configuration from each family, paired by Bend Type and Bend ID. Runtime changes to numeric parameters work within the selected family. Changing family or axis also requires changing the shader keyword. Keep overlapping cameras and renderers on a coherent Bend Type/ID scheme.

| Family | Practical use |
| --- | --- |
| Classic Runner | Curved horizon with an unbent band near the player. Primary candidate for a fixed-heading chase camera. |
| Little Planet | Parabolic world silhouette for Rowan miniature worlds and magical vistas. Use authored collision if players walk a genuinely spherical surface. |
| Cylindrical Tower | Vertical cylinder-like wall impression for tower chambers or a surreal shaft. |
| Cylindrical Rolloff | Rounded side and track perimeter impression, especially distanced road dressing. |
| Spiral Horizontal | A one-sided horizontal sweep for impossible turns and dungeon transitions. |
| Spiral Horizontal Double | Independent positive/negative sides for mirrored arena impressions. |
| Spiral Horizontal Rolloff | A horizontal curl with falloff for less abrupt visual boundaries. |
| Spiral Vertical | Rises or plunges visually for horror, portals and spectacle routes. |
| Spiral Vertical Double | Two direction and radius settings for large mirrored vertical spaces. |
| Spiral Vertical Rolloff | A controlled vertical warp for vistas and chamber boundaries. |
| Twisted Spiral | Combined twist and curve. Keep its pivot close to the scene origin. Use for short cinematic or noninteractive effects. |

Parabolic modes grow in displacement away from the pivot and have camera-angle limits. Spiral modes can be seen from more directions, with more shader work and potential stretch on tall meshes or tight radii. Additional subdivisions can make low-tessellation meshes bend more smoothly, at a vertex cost. Normal transformation is optional and uses mesh tangent data. [Bend types](https://amazing-assets.gitbook.io/curved-world/bend-types.md) · [Instruction counts](https://amazing-assets.gitbook.io/curved-world/instructions-count.md)

## Rendering and gameplay

Use one authoritative coordinate system for gameplay. In precision platforming, keep the player, its camera target, interactables, moving platforms, navmesh and all takeoff and landing surfaces in physical space. The gallery divides its route from the shader-bent scenery and explicitly disables scenery colliders. A camera ray through a displaced visual can miss its physical target. For a distant visual marker or rigid decoration, the supplied CurvedVisualAnchor evaluates the vendor CPU transform against a separate visual child. Give that child a conventional material and do not attach gameplay colliders to it. This is a forward mapping. It does not convert a clicked screen point into a valid physical ray or bend a collider surface. [CPU transform](https://amazing-assets.gitbook.io/curved-world/non-shader-bending.md)

The vendor Camera helper widens culling. Its Bounding Box helper grows renderer bounds to catch meshes before vertex displacement and help retain offscreen shadow casters. A controlled frustum-edge probe admitted a cloned mesh after enlarging its bounds from 1 m to 3 m. In this vendor version the helper changes shared Mesh.bounds on MeshFilter objects. Test on an isolated clone or prefer per-renderer bounds where the mesh is reused by unaffected objects. Use measured conservative bounds, then check draw counts and LOD at each camera distance. Visibility bounds and physics bounds are separate. Keep navmeshes and gameplay LOS in physical space. Use author-built physical curvature for walkable terrain where presentation and collisions must coincide. [Culling](https://amazing-assets.gitbook.io/curved-world/mesh-disappearing-and-early-culling.md) · [Runtime API](https://amazing-assets.gitbook.io/curved-world/scripts-and-run-time-api.md)

Controller state is global per Bend Type/ID. The gallery's split view uses one shared world bend. For independent bends, use separate IDs and appropriately assigned renderers or render each camera with explicitly scoped state, including its shadow work. Do not change a shared controller in competing camera updates. The vendor split-screen example duplicates its track and material sets. [Multiple bends](https://amazing-assets.gitbook.io/curved-world/tutorial-4-multiple-bends.md)

The vendor ships URP Lit, Complex Lit, Baked Lit, Simple Lit, particles, sprites, tree and terrain options. Terrain detail/grass can require a compatible pipeline asset and global detail overrides. Test samples in a separate profile before touching the destination's renderer. Custom water must bend after waves and before view projection, with matching normal and depth calculations. Reflection probes retain their own capture/culling state. Test probe and planar reflection separately. Particle vertex inputs need world-space position consistency and correct render bounds. [Terrain and grass](https://amazing-assets.gitbook.io/curved-world/unity-terrain-and-grass-shaders.md) · [Shader Graph](https://amazing-assets.gitbook.io/curved-world/custom-shaders/shader-graph.md) · [Custom shader passes](https://amazing-assets.gitbook.io/curved-world/custom-shaders/hand-written-shader.md)

## PSX rendering

The studio example is a new opaque URP shader and materials. Its ordering is authored deformation in object space, Curved World using world-space geometry, lighting and normal transforms at the bent position, then camera projection and screen-grid snapping. The shading pass combines ordinary and affine UV interpolation, point sampling, 32-level quantization and scene fog. The 32×32 blockwork texture is studio-generated. The ShadowCaster uses the same bend and normals in light space before shadow bias. It omits camera-grid snapping, which would otherwise cause shadows to depend on gameplay camera resolution. Small raster-edge differences are expected. This example is forward-rendered and has no depth-normals or MotionVectors pass, so test screen-space effects and temporal features before adopting it broadly.

For Rowan's existing SeventhDay shader, preserve its asset and create a project-local variant. The established shader uses world snapping, point sampling, vertex lighting and subtle affine distortion. Compare world-space snap before and after the bend against the gallery's screen-space approach. Use matching object deformation and bend in Forward and ShadowCaster, and also in any depth, normals and motion-vector passes that the destination actually relies on. Keep fog, shadow lookup, lights and reflections based on the post-bend world position. [Existing Rowan style in the Polyquest transfer](../Polyquest/README.md)

Gen5 Toolkit 335206 currently ships a separate custom SRP and the author lists URP as incompatible. Keep Rowan's URP pipeline. A Gen5-specific Curved World shader would require a separate compatibility port and explicit pass-by-pass validation. No Gen5 asset was imported for this assignment. [Official Gen5 listing](https://marketplace.unity.com/packages/tools/game-toolkits/gen5-toolkit-335206)

## Gallery evidence

[Gallery scene](Transfer/Assets/LunaWolf/CurvedWorldGallery/Curved%20World%20Gallery.unity) uses Polyquest cliff faces, floating rock markers, a stone bridge and a floating island around an authored physical walkway. Press **WASD** to walk, **Space** to jump and **[ / ]** to select the bend family. **– / +** adjusts intensity, **Page Up / Down** moves the pivot where supported, and **V** reverses curvature sign. **T** animates intensity, **, / .** changes speed, **P** toggles the retro treatment and **C** enables a second view with shared bend state. Longer reversals of a bend axis use a different documented axis keyword. Twisted Spiral keeps its pivot fixed at the origin.

[Gameplay captures](Media) includes one 960×540 screenshot and one 24 fps H.264 MP4 per family, plus an unbent baseline still. All clips were captured from the actual Play Mode camera while driving the CharacterController. [Gameplay checks](gameplay-checks.txt) includes the raycast, visual anchor, two-camera, shadow, and forced LOD probes. Each family recorded 12.08 m of physical movement and a jump, with stable flat-floor rays and no enabled scenery colliders.

The moving platform probe produced about **5.69 m** of visual displacement. Its render-only anchor matched the vendor CPU transform within the resolution of the measurement. The ray through its original position hit the collider, while the ray through the bent visual missed it. Two camera render requests returned distinct images using the same bend state. The shadow toggle changed the render, and forcing LOD0 and LOD1 produced different images. All gallery renderer bounds intersected the primary camera frustum in the sampled pose. Automatic LOD thresholds and scene-specific culling still need camera sweeps in each destination.

The [frame-time samples](performance.csv) use 60 uncaptured Editor Play Mode frames per family after a short warm-up, with one gameplay camera and VSync off. The median frame interval was **7.75 ms** unbent and **7.38–9.15 ms** across the bent presets. The p95 range across bent presets was **10.85–13.72 ms**. These are single-machine scene measurements. Bending changes visible screen coverage, so GPU times are not a per-vertex cost comparison, and some frames did not return GPU timings.

All 16 vendor scenes opened in the studio's Unity 6.4 validation editor, with zero missing MonoBehaviour scripts. Four scenes contain null or missing shader/material slots, including unfinished tutorials. The [scene audit](vendor-scene-audit.tsv) records the exact cases. Terrain shader-template warnings also appeared during import. The gallery validates the opaque mesh path. Production water, terrain details, particles, reflections, independent per-camera bends and destination navigation remain unverified.

## Windows build

The [Windows build record](windows-build.txt) reports a successful Windows x64 build with zero errors and two warnings. The standalone gallery initialized on Direct3D 12 and ran for ten seconds without startup exceptions or shader errors in the player log. The complete build is local at UserSettings/MovingViolationIntake/CurvedWorldBuild. The gameplay clips and detailed controls were tested in Unity Play Mode. No other project was modified.
