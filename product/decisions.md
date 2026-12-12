# Decisions

- 2026-12-12: Requirements-only V3 kept as tag `v3-requisitos` (and a zip) before any extra feature, as a safe fallback.
- 2026-12-12: Target person = controller receiving incoming flights; second audience = classmates testing for 5 minutes. They decide what must be visible.
- 2026-12-12: Login copies the clean reference (light dot grid, white card) with an airliner mascot instead of an orange blob: it follows the cursor and leaves a blue radar trail. An airliner, not a rocket, so it matches the planes on the map.
- 2026-12-12: Light theme for the whole app, set by the login reference.
- 2026-12-12: Home page (settings and data, with tabs) stays separate from the simulation workstation; the user wants settings in their own place.
- 2026-12-12: Flight levels added. Conflict = too close horizontally AND vertically. Missing level in the file = FL300, so old files keep working.
- 2026-12-12: The controller chooses between solving by speed or by level.
- 2026-12-12: Speed and level can always be edited by hand from the plane or its strip.
- 2026-12-12: 3D view fills the whole workstation; strips and badge float on top, semi-transparent. Planes drawn as real airliner silhouettes with an aura.
- 2026-12-12: "How to explain it" notes go in each PR description, never in the code; code keeps short comments only.
- 2026-12-12: Feature branches start from `version-3` and merge back into `version-3`; `main` only gets the final result.
