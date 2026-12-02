# Asset selection

1. **Polyquest**. Rock_Platform_A, Rock_Blocky_C, Cliff_K and Cliff_R cover island footings and cliff profiles. The [module source map](module-sources.tsv) identifies placements. Use studio-authored collision decks for precision traversal.
2. **Studio castle and ruins**. The gatehouse, courtyard, crossing and temple fill the current architectural gap. Ancient City Ruins provides an owned stone-block source. Medieval Stronghold / Dwarven Town is still a candidate for replacement towers and gate pieces.
3. **KayKit Dungeon Remastered**. The imported subset includes grates, rocky floors, foundations and broken tiles. Choose individual short-listed pieces from the prefab catalogue. The source archive contained 283 prefabs, of which 28 were selected for this intake.
4. **Clockwork and platforming**. Studio-authored gears, supports and axles cover the first-pass silhouettes. Moving, rotating and crumbling decks are references for integrating the art with Rowan's existing gameplay architecture.
5. **Curved World**. Use the five gallery materials for vistas. Keep real landings in the unbent traversal mesh.
6. **Guardian lead**. The historical inventory surfaced Mini Legion Rock Golem PBR HP Polyart (94707). The demo uses an unrigged stone stand-in. Undergrounds and seven component entitlements and caches were found. Their complete payloads remain candidates for separate visual inspection.

The authenticated Editor returned no entitlement for the nine requested free listings. The tested entitlement claim redirected to Unity ID sign-in in the storefront. See the [manifest](asset-manifest.csv) for each exact ID and URL. None of the nine were imported.

All nine official listings displayed Free and the Standard Unity Asset Store EULA. Their payload dependencies remain unverified while access is pending.

### Additional free candidates

- Kevin Iglesias's Giant Monster Model has a flat-shaded golem variant and publishes 2022.3 URP compatibility. It includes no animations. An actual Unity 6 import is still needed. [Giant Monster Model - Golem](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/giant-monster-model-golem-278960)
- The free Stylized Fantasy Armory has chains, a wheel, workshop pieces and an arch with publisher-listed URP support. Consider selective decorative props if the studio archive lacks them. [Stylized Fantasy Armory](https://assetstore.unity.com/packages/3d/environments/fantasy/stylized-fantasy-armory-low-poly-3d-art-249203)

Ancient City Ruins 1.0 completed its licensed download. A selective local import restored 487 dependency files with zero GUID conflicts or excluded serialized references. The selection includes horizontal ancient blocks, individual stone blocks and one vertical block. See the package manifest for exact paths. The published gallery build predates the ruins intake, so these files have separate readiness status and are absent from the gallery dependency closure.

The [Undergrounds content leads](undergrounds-content-leads.csv) point to matching entries in the earlier intake catalogues. Favor grates, mechanism silhouettes and pipes as kitbash references. The industrial texture treatment can clash with Rowan's fantasy palette. Asset-specific compatibility remains as recorded in the original intake.

The second Unity scan instantiated 253 available Ancient City Ruins prefabs from the restored tree, including nested dependencies. It reported zero missing scripts or unsupported shader slots. This structural check does not replace render inspection. The complete house and platform assemblies include dozens of component colliders. For Rowan, prefer selected stone blocks and ornament meshes, apply the independent limestone variant, and author simple matching collision before promoting the assembly. [Ruins prefab audit](ruins-prefab-audit.csv)
