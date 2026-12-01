# Unity Sandbox

Personal Unity Sandbox for Testing & Prototyping.

A lightweight repository for experimenting with Unity game mechanics, UI, animation, rendering, and assets. No Unity project or render pipeline is preselected.

## Getting started

1. Install Git and Git LFS, then run `git lfs install` before cloning or adding assets.
2. Clone this repository. Create or copy your Unity project into its root so that `Assets/`, `Packages/` and `ProjectSettings/` sit beside the Git configuration files. If Unity Hub requires an empty folder, create the project elsewhere and copy those directories into the clone.
3. In Unity Project Settings, use Visible Meta Files (where configurable) and Force Text asset serialization.
4. Commit Assets (including their .meta files), Packages and ProjectSettings. Generated cache and build files are ignored.

## Large assets

Git LFS is configured for common large binary source assets, including PSD/PSB, FBX, Blender, uncompressed audio and video. Small PNG/JPG sprites remain regular Git files by default to conserve LFS usage. Track additional large files before committing them with `git lfs track "path/to/file"`, then commit the updated .gitattributes.

Git LFS storage and bandwidth are subject to your GitHub plan.

## Scope

Use `main` for small experiments. Create branches as needed for larger prototypes. No gameplay code or sample assets are included.
