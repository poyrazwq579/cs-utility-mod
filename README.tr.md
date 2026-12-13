# CS Utility Mod
Counter-Strike 2 için sunucu tarafı eklenti (CounterStrikeSharp, C#): bomba pratik modu, harita bazlı lineup kütüphanesi ve antrenman sunucu araçları.

English: [README.md](README.md)

| Alan | Değer |
|---|---|
| Durum | v0.1.0 iskelet (sunucuda henüz test edilmedi) |
| Modüller | software, research |
| Başlangıç | 2026-12-13 |

## Klasör yapısı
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

## Hızlı başlangıç
```
dotnet build software/src/cs-utility-mod/CsUtilityMod.csproj -c Release
```
Sunucu kurulumu ve komut listesi: [docs/reference/server-setup.md](docs/reference/server-setup.md). CI her PR'da derler ve kopyalanmaya hazır `addons/` artifact'ı yükler.

## Yapay zeka ajanı devri
Güncel durum ve sıradaki adımlar `HANDOFF.md` içinde. Kurallar `CLAUDE.md` içinde.
