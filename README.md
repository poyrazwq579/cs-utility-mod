# CS Utility Mod
Server-side Counter-Strike 2 plugin (CounterStrikeSharp, C#): grenade practice, per-map lineup library and practice server tools.

Türkçe: [README.tr.md](README.tr.md)

| Field | Value |
|---|---|
| Status | v0.1.0 skeleton (not yet tested on a server) |
| Modules | software, research |
| Started | 2026-12-13 |

## Folder structure
```
cs-utility-mod/
├─ docs/
│  ├─ requirements.md
│  ├─ devlog/
│  ├─ decisions/
│  └─ reference/
├─ software/
│  ├─ src/
│  ├─ scripts/
│  ├─ config/
│  └─ tests/
└─ research/
   ├─ notes/
   ├─ experiments/
   ├─ measurements/
   └─ sources/
```

## Quick start
```
dotnet build software/src/cs-utility-mod/CsUtilityMod.csproj -c Release
```
Server setup and command list: [docs/reference/server-setup.md](docs/reference/server-setup.md). CI builds every PR and uploads a ready-to-copy `addons/` artifact.

## AI agent handoff
See `HANDOFF.md` for current state and next steps. Rules live in `CLAUDE.md`.
