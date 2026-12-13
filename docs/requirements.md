# Gereksinimler

## Amaç
CS2 için, yalnız sunucu tarafında çalışan bir utility (bomba) antrenman eklentisi. Altyapı: CounterStrikeSharp ([ADR-0002](decisions/ADR-0002-cs2-counterstrikesharp.md)).

## Fonksiyonel gereksinimler
### F1 — Bomba pratik modu
- Smoke / flash / HE / molotov-incendiary atışını kaydet (atış pozisyonu, açı, tür).
- Son atışı tekrar oynat (rethrow), oyuncuyu atış noktasına geri al.
- Atış rotasını (trajectory) çiz.

### F2 — Lineup kütüphanesi
- Haritaya göre lineup kaydet: ad, tür, pozisyon, bakış açısı, not.
- Menüden lineup seç → pozisyona ışınlan.
- Kayıt formatı: dosya tabanlı (JSON) {{depolama kararı açık}}.

### F3 — Antrenman sunucu araçları
- Sınırsız para, sınırsız bomba, uzun ısınma / tur süresi.
- Bot ekle / kaldır / yerleştir.
- noclip (yalnız pratik modunda).

## Ar-Ge soruları
- CSS'te bomba projectile entity'sinden başlangıç hızı ve konumu nasıl okunur?
- Rota çizimi için en ucuz yöntem (beam entity vs particle)?
- Mevcut projelerden (MatchZy practice, açık kaynak lineup eklentileri) farkımız ne olacak?

## Kabul kriterleri
- {{TBD — her F için ölçülebilir kriter}}
- Eklenti CS2 dedicated server'da hatasız yüklenir; CSS güncel sürümüyle uyumlu.
