# ADR-0002: CS2 haritası ve cs_script
- Tarih: 2026-12-13
- Durum: Yerini aldı (ADR-0003: resmi haritalar kullanılacak)
## Bağlam
Hedef bir CS2 ısınma haritası ve ondan video üretmek. Seçenekler: research/notes/2026-12-13-cs2-mod-platform.md
## Karar
Harita CS2 Workshop Tools ile yapılır, mantığı Valve'ın cs_script sistemiyle (JavaScript) yazılır.
## Sonuçlar
- Artı: resmi araç; Metamod, .NET ve ayrı sunucu gerekmez; harita Workshop'ta paylaşılabilir.
- Eksi: yalnız kendi haritamızda çalışması beklenir, resmi haritalarda denenmedi.
- Kabul için: Workshop Tools kurulup boş bir haritada cs_script çalıştırılacak.
