# Technical compatibility

The isolated project uses Unity 6000.4.10f1, URP 17.4.0 and Input System 1.18.0. See the prefab audit for imported vertices, triangle estimates, aggregate rendered bounds, collider types, LODs, animation, missing scripts and unsupported material slots.

Worldwheel uses independently authored limestone, moss, slate, oak, iron and brass variants with a 32×32 texture. The prior Curved Gallery shader supplies point sampling, quantization, fog, snap and affine-style interpolation. Rowan's exact SeventhDay vertex lighting and dithering require validation against its actual shaders.

Scene controllers configure Classic Runner, Little Planet, Cylindrical Tower, Spiral Vertical and Spiral Horizontal. The gameplay route uses unbent physical surfaces. Curved geometry has no enabled gameplay colliders. The prior measured moving-platform visual offset was 5.688 m and the visual-position ray missed. See [ACP's prior physics notes](../CurvedWorld/gameplay-checks.txt).

Per-mode culling, shadow, LOD, alternate-camera and animated spiral transition qualification remain open on the actual production renderer.

The Play Mode performance comparison uses the same skyline camera with all bends off and on, 60 frames per state, after a 12-frame warm-up. Frame metrics use unscaled editor frame intervals rather than Windows player benchmarks. Draw-call figures are a second 60-frame UnityStats Editor sample at the same skyline viewpoint. Memory is the overall Unity counter, including editor overhead. See [performance.csv](performance.csv).

The [mode probe](curved-mode-checks.csv) isolates each controller and compares undeformed renderer bounds and transformed centre points against two camera frusta. Classic Runner had zero sampled centre displacement at this placement. Cylindrical Tower moved a sampled centre by 0.021 m and Little Planet by 0.820 m. The spirals reached 18.005 m and 23.046 m. Changing the two spiral angles by 9° moved sampled centres by about 2 m. These are point and bounds probes rather than per-pixel visibility measurements. With LOD absent on the bent instances, the probe cannot validate LOD transitions. The scene has shadow casters, but this is not a shadow-pass consistency test.
