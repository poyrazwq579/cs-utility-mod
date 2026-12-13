# CS2 test sunucusu kurulumu

> Sürümler doğrulanmadı; kurarken gerçek sürümü buraya yaz.

| # | Adım | Not |
|---|---|---|
| 1 | SteamCMD ile CS2 dedicated server: `app_update 730 validate` | Linux veya Windows |
| 2 | Metamod:Source 2.x (dev build) → `game/csgo/` içine aç | {{sürüm}} |
| 3 | `game/csgo/gameinfo.gi` → `Game_LowViolence csgo_lv` satırının altına `Game csgo/addons/metamod` | CS2 her güncellemede bu dosyayı geri alabilir |
| 4 | CounterStrikeSharp "with-runtime" paketi → `game/csgo/` içine aç | {{sürüm}} |
| 5 | Sunucuyu başlat, konsolda `meta list` ve `css_plugins list` | İkisi de cevap vermeli |
| 6 | CI artifact'ı (`addons/...`) → `game/csgo/` içine aç | `plugins/CsUtilityMod/CsUtilityMod.dll` |
| 7 | Oyunda `!prac` | "[CSU] Pratik modu AÇIK" |

## Komutlar (v0.1.0)
| Komut | Ne yapar | Özellik |
|---|---|---|
| `!prac [on\|off]` | Pratik cvar setini uygular | F3 |
| `!noclip` | noclip aç/kapat | F3 |
| `!bot [t\|ct]`, `!botplace`, `!kickbots` | Bot yönetimi | F3 |
| `!back` | Son atış noktasına ve bakış açısına dön | F1 |
| `!last` | Son atış verisi (tür, konum, açı, v0) | F1 |
| `!lsave <ad> [not]` | Bulunduğun yeri lineup olarak kaydet | F2 |
| `!lineups` | Harita lineup menüsü → ışınlan | F2 |
| `!ldel <ad>` | Lineup sil | F2 |

Rota çizimi: CS2'nin kendi `sv_grenade_trajectory_prac_*` cvar'larıyla (pratik modunda açık).
Lineup dosyaları: `addons/counterstrikesharp/plugins/CsUtilityMod/lineups/<map>.json`.
