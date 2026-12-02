# Project Worldwheel

The Worldwheel Asset Gallery contains 20 modular prefabs under Assets/LunaWolf/WorldwheelAssetGallery. The route covers islands, fortress architecture, ruined crossings, a dungeon, clockwork and three platform mechanisms before the guardian display and curved skyline. Use WASD to move, Space to jump, brackets to change station and R to reset.

- [Asset recommendations and acquisition](ASSET_SELECTION.md)
- [Package and entitlement manifest](asset-manifest.csv)
- [Unity prefab audit](prefab-catalogue.csv)
- [Module source references](module-sources.tsv)
- [Rowan transfer](ROWAN_TRANSFER.md)
- [Technical findings](compatibility.md)

The search covered the historical master inventory with 2,121 data rows, its November 16 sheet, November 22 ownership workbook, ACP ownership records, Unity archives and the authenticated Editor's entitlement list. The nine requested free entitlements were claimed on 2026-12-02. No money was spent. KayKit Dungeon Remastered and Ancient City Ruins were downloaded through existing entitlements and selectively imported. The licensed ruins arrived after gallery construction. The gallery itself uses the sources identified in its dependency closure. Licensed source archives remain in the owning Unity cache.

## Validation and media

- [Play Mode traversal and raycasts](gameplay-checks.txt)
- [Frame time and memory comparison](performance.csv)
- [Windows x64 build](windows-build.txt)
- [Actual Unity screenshots and H.264 gallery clips](Media/README.md)

Unity inspected 48 gallery and KayKit prefabs with no missing scripts or unsupported material slots. The walkthrough reached the far end through gameplay input. A separate 45-sample probe checked each mechanical deck and measured zero render-to-collider bounds-centre drift. The PSX variants are ACP reference materials. Rowan's exact SeventhDay integration and production performance remain unverified.
