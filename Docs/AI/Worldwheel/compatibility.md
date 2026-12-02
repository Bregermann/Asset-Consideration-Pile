# Technical compatibility

The isolated project uses Unity 6000.4.10f1, URP 17.4 and Input System. See the prefab audit for imported vertices, triangle estimates, aggregate rendered bounds, collider types, LODs, animation, missing scripts and unsupported material slots.

Worldwheel uses independently authored limestone, moss, slate, oak, iron and brass variants with a 32×32 texture. The prior Curved Gallery shader supplies point sampling, quantization, fog, snap and affine-style interpolation. Rowan's exact SeventhDay vertex lighting and dithering require validation against its actual shaders.

Scene controllers configure Classic Runner, Little Planet, Cylindrical Tower, Spiral Vertical and Spiral Horizontal. The gameplay route uses unbent physical surfaces. Curved geometry has no enabled gameplay colliders. The prior measured moving-platform visual offset was 5.688 m and the visual-position ray missed. See [ACP's prior physics notes](../CurvedWorld/gameplay-checks.txt).

Per-mode culling, shadow, LOD, alternate-camera and animated spiral transition qualification remain open on the actual production renderer.
