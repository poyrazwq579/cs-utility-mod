# Resmi haritalarda bomba rehberi
- Tarih: 2026-12-13
- Soru: Resmi ranked haritalarda bomba antrenmanını en az işle nasıl yaparız?
- Düzenek: CS2 araç modu (`-tools -addon cs_script_demo`), yerel sunucu, `sv_cheats 1`

## Oyunda denenenler
| Deneme | Sonuç |
|---|---|
| Valve'ın `cs_script_demo` haritası | Çalıştı: `setup.js` ayarları değişti, bomba scripti havadaki bombayı izleyip yolunu çizdi |
| Addon scriptini `de_dust2`'de çalıştırmak | Çalıştı: `map_workshop cs_script_demo de_dust2`, sonra `ent_create point_script`. `StartTraining` komutu `sv_infinite_ammo` değerini 0'dan 1'e çevirdi |
| Dust2'de smoke atıp `annotation_create grenade smoke` | Durulacak yer (`main`) ve nişan (`aim_target`) kaydedildi. Hedef (`destination`) oluşmadı; nedeni bilinmiyor, oyun penceresi gizliydi |
| `annotation_save <ad>` | `annotations/local/<ad>/<ad>.txt` dosyasına yazıldı, dosya okunabilir metin (kv3) |
| Script ile diske kayıt (`SetSaveData`) | Yerel addon'da hata verdi: `Failed to write map save file` |

## CS2'nin harita rehberi (annotations)
- Komutlar: `annotation_create`, `annotation_save`, `annotation_load`, `annotation_reload`, `annotation_clear`, `workshop_annotation_submit`.
- Düzenleme için: `sv_allow_annotations_access_level 2`.
- Bir atış üç düğümdür: `main` (durulacak yer), `aim_target` (nişan), `destination` (hedef).
- İsabet ölçümü hazır: `destination` düğümünde `DistanceThreshold` var, Valve'ın Dust2 örneğinde 80 birim.
- Sınır: 300 not çevrimdışı, 30 çevrimiçi.
- Valve'ın hazır rehberleri oyunun içinde: 9 haritada 56 atış (54 smoke, 2 molotof). Dust2'de 7 smoke, flash hiç yok.

## cs2util.com/dust2
| Konu | Gözlem |
|---|---|
| İçerik | Dust2 sayfasında 105 atış: 68 smoke, 21 flash, 13 molotof, 3 HE |
| Taraf | 66 T, 33 CT, 6 ortak |
| En çok atış olan bölgeler | Mid 29, A Long 25, B 15 (ayrıca B site 9), A Short 10 |
| Atış şekli | Çoğu ayakta (90) ve sol tuşla (96); 63'ü zıplamalı |
| Her kayıtta | Atış konumu, bakış açısı, düştüğü yer, hareket, tuş, zorluk, nişan görseli, kısa video |
| Uygulaması | Windows uygulaması: bomba, prefire, sprey ve keskin nişancı antrenmanı |

Buradan aldığımız ders: bir atışı anlatmak için durulacak yer, nişan, hareket/tuş ve kısa video yeterli.

Kullanım sınırı: sitede içeriğin kullanımına izin veren bir koşul veya lisans bulunamadı. Metin, görsel, video ve koordinatları kopyalanmaz; hangi atışların önemli olduğunu görmek için bakılır, atışlar oyunda kendimiz yapılıp kaydedilir.

## Açık sorular
- `destination` düğümü hangi koşulda oluşuyor?
- Rehber, araç modu olmadan normal CS2 antrenmanında yükleniyor mu?
- Güncel ranked harita havuzu hangisi?

## Kaynaklar
- https://www.cs2util.com/dust2
- https://github.com/kellran/annotations
- https://win.gg/heres-how-to-use-and-create-map-guides-in-cs2/
- Oyun dosyaları: `pak01_dir.vpk` > `annotations/official/`, `cs_script_demo/maps/scripts/grenadetraining.js`
