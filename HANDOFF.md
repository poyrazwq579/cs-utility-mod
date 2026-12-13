# HANDOFF — CS Utility Mod
**Güncelleme:** 2026-12-13 22:15 · **Güncelleyen:** Claude (bulut oturumu)

## Durum (1-2 cümle)
CS2 / CounterStrikeSharp eklentisi v0.1.0 iskeleti yazıldı (F1–F3 temel komutlar). Henüz derlenmedi ve sunucuda test edilmedi.

## Son yapılanlar
- ADR-0002 (Önerildi): CS2 + CounterStrikeSharp
- `docs/requirements.md` dolduruldu
- `software/src/cs-utility-mod/` eklenti kodu, `.github/workflows/build.yml`, `docs/reference/server-setup.md`

## Açık sorun / blokaj
- Derleme doğrulanmadı (bulut oturumunda NuGet kapalı)

## Açık sorular
- Test sunucusu Linux mu Windows mu, nerede çalışacak?
- Gerçek rethrow (sunucuda bomba yeniden fırlatma) v0.2 kapsamında mı?
- Mevcut projelerden (MatchZy practice, açık kaynak lineup eklentileri) farkımız ne?

## Yapılacaklar
- [ ] `dotnet build` — hata ve uyarıları düzelt, CounterStrikeSharp.API sürümünü sabitle
- [ ] Test sunucusu kur (`docs/reference/server-setup.md`)
- [ ] `requirements.md` kabul kriterlerini yaz
- [ ] ADR-0002'yi iki geliştirici onaylayınca Kabul yap

## Sıradaki adımlar (sırayla)
1. İlk derleme (CI veya yerel), API uyumsuzluklarını düzelt
2. Test sunucusunda !prac → bomba at → !back → !lsave / !lineups akışını dene
3. Rethrow için Ar-Ge notu (`research/notes/`)

## Dokunma
- `CLAUDE-RULES.md` (ortak kopya)

## Kritik dosyalar
- `CLAUDE.md` — kurallar
- `docs/requirements.md` — gereksinimler
- `software/src/cs-utility-mod/CsUtilityModPlugin.cs` — giriş noktası

## Doğrulama
- Derle: `dotnet build software/src/cs-utility-mod/CsUtilityMod.csproj -c Release`
- Çalıştır: `docs/reference/server-setup.md`

## Kısıtlar / kararlar
- Yalnız sunucu tarafı (VAC riski yok); main'e doğrudan push yok
- Disk I/O oyun thread'inde değil; CSS Vector/QAngle frame dışında saklanmaz

---
## Geri dönüş (Claude Code'a döndüğünde)
> HANDOFF.md'yi oku. Aşağıdaki çıktı <Gemini/OpenCode>'den geldi. Uygulamadan önce mevcut kodla çelişkileri kontrol et, sonra uygula, devlog'a ekle, HANDOFF.md'yi güncelle.
