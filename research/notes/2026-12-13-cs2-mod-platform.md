# CS2 bomba antrenmanı: mod altyapısı
- Tarih: 2026-12-13
- Soru: Yerel sunucuda bomba antrenmanı için en küçük uygun altyapı hangisi?

## Bulgular
| Konu | Bulgu | Doğrulama |
|---|---|---|
| Son bombayı tekrar atma | `sv_rethrow_last_grenade` oyunda hazır, `sv_cheats 1` ister | Komut adı kurulu CS2'nin `server.dll` dosyasında bulundu; oyunda denenmedi |
| Yörünge önizleme | `sv_grenade_trajectory_prac_pipreview` | Adı `server.dll` ve `client.dll` içinde bulundu; oyunda denenmedi |
| Atış kaydetme/yükleme | MatchZy eklentisinde `.savenade`, `.loadnade`, `.rethrow` var | Dokümandan; denenmedi |

Sonuç: "son bombayı tekrar at" için mod yazmaya gerek yok. Oyunda hazır olmayan kısım, atışı adıyla kaydedip sonra geri yüklemek.

Güncelleme: hedef ısınma haritası olarak netleşti. Kendi haritamızda cs_script öne çıkıyor; öneri ADR-0002'de.

## Seçenekler
| | cfg dosyası | cs_script | CounterStrikeSharp |
|---|---|---|---|
| Dil | Konsol komutları | JavaScript / TypeScript | C# (.NET 8) |
| Sahibi | Valve (oyunun parçası) | Valve (oyunun parçası) | Topluluk |
| Gereken | Hiçbir şey | CS2 Workshop Tools | Metamod:Source, .NET SDK, ayrı sunucu |
| Atış kaydetme | Hayır | Mümkün görünüyor: `OnGrenadeThrow`, `OnPlayerChat`, `Teleport`, `SetSaveData` | Evet (MatchZy örneği) |
| Risk | Yetenek sınırlı | Resmi haritalarda çalışıp çalışmadığı doğrulanmadı | CS2 güncellemeleri geçici olarak bozabilir |

SwiftlyS2 ve ModSharp da var (C#); CounterStrikeSharp eklentileriyle uyumlu değiller, ekosistemleri daha küçük.

## Açık sorular
- cs_script resmi haritalarda (ör. Mirage) yerel sunucuda çalışıyor mu?
- `SetSaveData` diske yazıyor (API açıklaması, "experimental"); boyut sınırı bilinmiyor.
- API'de bombanın patlama olayı yok. Plan: `OnGrenadeThrow` ile bombayı yakala, `SetThink` ile durana kadar konumunu izle. Oyunda denenecek.

## Kaynaklar
- https://totalcsgo.com/commands/svrethrowlastgrenade
- https://developer.valvesoftware.com/wiki/Counter-Strike_2_Workshop_Tools/Scripting_API
- https://cdn.jsdelivr.net/npm/s2ts@0.6.2/types/point_script.d.ts
- https://github.com/roflmuffin/CounterStrikeSharp
- https://github.com/shobhit-pathak/MatchZy
- https://swiftlys2.net/
