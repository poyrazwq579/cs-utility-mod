# ADR-0002: Hedef oyun CS2, altyapı CounterStrikeSharp
- Tarih: 2026-12-13
- Durum: Önerildi

## Bağlam
ADR-0001 hedef oyunu ve mod altyapısını açık bıraktı. Mod yalnız sunucu tarafında çalışmalı; istemciye dokunan her şey VAC riski taşır.

## Seçenekler
| Seçenek | Dil | Artı | Eksi |
|---|---|---|---|
| CounterStrikeSharp (Metamod:Source üstünde) | C# / .NET | Olgun ekosistem, hot reload, config/lokalizasyon/DI API'leri | .NET runtime sunucuya kurulmalı; CS2 güncellemelerinde gamedata kırılabilir |
| Saf Metamod:Source eklentisi | C++ | Tam kontrol, runtime yok | Çok daha fazla tersine mühendislik, yavaş geliştirme |
| CS 1.6 / CS:GO (AMXX / SourceMod) | Pawn | Oturmuş altyapı | Ölü / azalan oyuncu tabanı |

## Karar
CS2 + CounterStrikeSharp, C#. Sürüm ve .NET hedefi: {{doğrulanmadı — ilk build'de sabitlenecek}}.

## Sonuçlar
- `software/src/` bir .NET sınıf kütüphanesi (plugin) olur; derleme çıktısı `addons/counterstrikesharp/plugins/<ad>/`.
- Test için CS2 dedicated server gerekir (Linux veya Windows).
- Risk: CS2 güncellemesi sonrası CSS sürümü güncellenene kadar eklenti çalışmayabilir.
- Benzer açık kaynak projeler var (MatchZy practice modu, lineup eklentileri); fark yaratacak özellik `docs/requirements.md` içinde tanımlanır.
