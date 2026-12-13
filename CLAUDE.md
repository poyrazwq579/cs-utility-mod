# Proje kuralları — CS Utility Mod

Genel kurallar: @CLAUDE-RULES.md (ortak kopya, elle düzenleme; bu dosya yalnız sapmaları ve projeye özel kuralları yazar).

## Proje özel
- Proje GitHub üzerinden ortak geliştirilir: dal → PR → squash merge, main'e doğrudan push yok.
- Bu projede `CLAUDE-RULES.md`, çalışan kişinin kişisel genel kurallarından önceliklidir.
- Hedef: CS2, altyapı: CounterStrikeSharp (C#, .NET 8) — [ADR-0002](docs/decisions/ADR-0002-cs2-counterstrikesharp.md).
- Eklenti kodu `software/src/cs-utility-mod/`; C# dosya adları PascalCase (dil kuralı istisnası).
- CSS `Vector`/`QAngle` native belleğe işaret eder: frame dışında saklama, `Storage/Vec3`'e kopyala.
- Disk I/O oyun thread'inde yapılmaz (`Task.Run` + `Server.NextFrame`).

## Commit kapsamları
feat(mod): …  fix(mod): …  exp(research): …  docs: …  chore: …
