# ADR-0003: Resmi haritalar ve CS2 harita rehberi
- Tarih: 2026-12-13
- Durum: Önerildi
## Bağlam
Kendi haritamız yerine CS2'nin resmi ranked haritaları kullanılacak. Deneyler: research/notes/2026-12-13-official-maps-guides.md
## Karar
Atışlar CS2'nin yerleşik harita rehberi sistemiyle (annotations) hazırlanır. cs_script yalnızca rehberin yapamadığı bir şey gerekirse eklenir.
## Sonuçlar
- Artı: kod gerekmez; durulacak yer, nişan, hedef ve isabet sınırı oyunda hazır; Workshop'a gönderme komutu var.
- Eksi: skor geçmişi yok; 300 not sınırı var (çevrimiçi 30).
- cs_script resmi haritada çalışıyor, ama araç modu ve konsol komutu gerektirdiği için başkalarına dağıtması zor.
- Kabul için: üç düğümü de (`main`, `aim_target`, `destination`) olan bir atış kaydedilecek ve araç modu olmadan normal CS2'de yüklenecek.
