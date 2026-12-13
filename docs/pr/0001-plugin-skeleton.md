## Özet
CS2 / CounterStrikeSharp eklentisi v0.1.0 iskeleti ve ADR-0002.

## Değişiklikler
- ADR-0002 (Önerildi): hedef CS2, altyapı CounterStrikeSharp (C#, .NET 8)
- `docs/requirements.md`: F1 bomba pratiği, F2 lineup kütüphanesi, F3 antrenman araçları
- `software/src/cs-utility-mod/`: `!prac`, `!noclip`, `!bot`, `!botplace`, `!kickbots`, `!back`, `!last`, `!lsave`, `!lineups`, `!ldel`
- `.github/workflows/build.yml`: build + `addons/` artifact
- `docs/reference/server-setup.md`: test sunucusu kurulumu + komut listesi
- README (EN+TR), CLAUDE.md, CHANGELOG, devlog, HANDOFF

## Doğrulama
- [ ] CI build yeşil (ilk derleme; yazıldığı ortamda NuGet kapalıydı)
- [ ] CounterStrikeSharp.API sürümü sabitlendi
- [ ] Test sunucusunda: `!prac` → bomba at → `!back` → `!lsave a` → `!lineups`

## Açık
- Gerçek rethrow (sunucuda bomba yeniden fırlatma) Ar-Ge, kapsam dışı
- ADR-0002 iki geliştirici onayıyla Kabul'e çekilecek
