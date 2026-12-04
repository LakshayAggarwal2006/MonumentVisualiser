# Visual upgrade for the Unity Monument Visualization System

This ZIP contains two replacement scripts:
- `MonumentData.cs`: five monuments with expanded history, architecture, significance and facts.
- `MonumentSystemBootstrap.cs`: redesigned dark/gold home screen, five centered cards, richer two-column guide panel, and stylized placeholder environments.

## Install
1. Stop Play mode in Unity.
2. Make a backup copy of these two existing scripts.
3. Extract this ZIP.
4. Copy the included `Assets` folder into the root of your Unity project and merge folders.
5. If asked to overwrite, replace **only** `MonumentData.cs` and `MonumentSystemBootstrap.cs`.
6. Return to Unity and wait for compilation.
7. Use Tools > Monument System > Build Starter Scene, then press Play.

This still uses stylized primitive models, not accurate photogrammetry or finished monument meshes. Replace them with appropriately licensed FBX models for a realistic final project. UI is built with Unity's built-in legacy UI components and uses LegacyRuntime.ttf for Unity 6 compatibility.
