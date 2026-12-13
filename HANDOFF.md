# HANDOFF — CS Utility Mod
**Güncelleme:** 2026-12-13 22:30 · **Güncelleyen:** Claude (bulut oturumu)

## Durum (1-2 cümle)
CS2 / CounterStrikeSharp eklentisi v0.1.0 iskeleti yazıldı (F1–F3 temel komutlar). Henüz derlenmedi ve sunucuda test edilmedi.

## Son yapılanlar
- ADR-0002 (Önerildi): CS2 + CounterStrikeSharp
- `docs/requirements.md` dolduruldu
- `software/src/cs-utility-mod/` eklenti kodu, `.github/workflows/build.yml`, `docs/reference/server-setup.md`

## Açık sorun / blokaj
- Derleme doğrulanmadı (bulut oturumunda NuGet kapalı)
- `feat/plugin-skeleton` dalı (3 commit) **henüz GitHub'da değil**: Claude bulut oturumu bu repoya push edemiyor (poyrazwq579 hesabında Claude GitHub App yok). Dal, kullanıcıya `cs-utility-mod-v0.1.0.bundle` olarak gönderildi.

## PR'ı açmak (PC'den, Claude Code ile)
```
git -C <repo> fetch <bundle-yolu> feat/plugin-skeleton:feat/plugin-skeleton
git -C <repo> push -u origin feat/plugin-skeleton
gh pr create --base main --head feat/plugin-skeleton --title "feat(mod): CS2 CounterStrikeSharp plugin skeleton v0.1.0" --body-file docs/pr/0001-plugin-skeleton.md
```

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
1. Dalı push et + PR aç (yukarıdaki komutlar); CI ilk derlemeyi yapar
2. İlk derleme (CI veya yerel), API uyumsuzluklarını düzelt
3. Test sunucusunda !prac → bomba at → !back → !lsave / !lineups akışını dene
4. Rethrow için Ar-Ge notu (`research/notes/`)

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
