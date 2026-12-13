# HANDOFF — CS Utility Mod
**Güncelleme:** 2026-12-13 23:01 · **Güncelleyen:** Claude Code

## Durum (1-2 cümle)
Hedef: resmi ranked haritalar için Türkçe bomba rehberi ve videolar. Altyapı önerildi (ADR-0003), henüz rehber dosyası yok.

## Son yapılanlar
- CS2 Workshop Tools kuruldu, cs_script ve harita rehberi Dust2'de denendi
- cs2util.com/dust2 incelendi (research/notes/2026-12-13-official-maps-guides.md)
- kalkanozgur depoya katıldı (yazma izni)

## Açık sorun / blokaj
- `annotation_create` hedef (`destination`) düğümünü oluşturmadı, nedeni bilinmiyor

## Açık sorular
- ADR-0003 ve ilk sürüm (Dust2, 5 smoke) kabul mü?

## Yapılacaklar
- [ ] İlk smoke'u üç düğümüyle kaydet

## Sıradaki adımlar (sırayla)
1. Dust2'de bir smoke'u `main`, `aim_target` ve `destination` ile kaydet
2. Rehberi araç modu olmadan normal CS2'de yükle, ADR-0003 durumunu güncelle
3. Kalan 4 smoke'u seç ve kaydet

## Dokunma
- `CLAUDE-RULES.md` (ortak kopya)

## Kritik dosyalar
- `CLAUDE.md` — kurallar
- `docs/requirements.md` — gereksinimler

## Doğrulama
- Oyunda: `sv_allow_annotations_access_level 2`, sonra `annotation_load <ad>`

## Kısıtlar / kararlar
- Rehber başına 300 not (çevrimiçi 30), bir atış en fazla 3 not
- cs2util.com içeriği kopyalanmaz

---
## Geri dönüş (Claude Code'a döndüğünde)
> HANDOFF.md'yi oku. Aşağıdaki çıktı <Gemini/OpenCode>'den geldi. Uygulamadan önce mevcut kodla çelişkileri kontrol et, sonra uygula, devlog'a ekle, HANDOFF.md'yi güncelle.
