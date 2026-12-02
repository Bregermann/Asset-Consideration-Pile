# Rowan transfer

1. Restore the licensed URP edition of Curved World (173251) and Polyquest Worlds Full Pack Vol.1 (74631). Reuse installed sources where their GUIDs match. Consult [transfer.tsv](transfer.tsv) for the recursive exact dependency closure and [module-sources.tsv](module-sources.tsv) for the nested source prefab roles.
2. Restore the CurvedGallery shader and sidecar from [ACP’s existing transfer](../CurvedWorld/Transfer/Assets/LunaWolf/CurvedWorldGallery). Use the destination's existing URP and Input System. The licensed shader includes and runtime controller must resolve for the gallery scene.
3. Copy selected assemblies and their metadata from [Transfer/Assets](Transfer/Assets). Open Worldwheel Asset Gallery.unity in the licensed reference project. The active ACP location is Assets/LunaWolf/WorldwheelAssetGallery. Use 01–12 for foundations, fortresses and ruins. Use 13–17 for platform and clockwork references. Module 18 has a guardian stand-in.
4. Use flat materials on gameplay surfaces and Scenery bend 0–4 on unreachable geometry. The full scene provides the five mode, pivot and ID configurations. If you transfer the scenery by itself, recreate its controller setup and verify sight lines in the destination. Give any genuinely traversable curved geometry real matching meshes and colliders.
5. Keep the gallery walker and vendor demos out of production scenes. Validate Rowan's exact shaders, fog, snapping and lighting before approving the aesthetic. KayKit is a separately audited floor and grate source. Use the prefab catalogue to restore only the candidates you select.

The tests use the isolated Unity project inside ACP at UserSettings/MovingViolationIntake/CurvedWorldLab. The external tracked Transfer tree allows the documentation checkout to open without importing files whose licensed dependencies are absent.

Ancient City Ruins is an optional source for selected blocks and ornaments. [Its separate inventory](ruins-prefab-audit.csv) includes paths, GUIDs, material and mesh references, measured bounds and component collider counts. Restore from the licensed archive if selected. This package is outside the published gallery's required closure.
