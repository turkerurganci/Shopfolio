# T613 — metin karşılaştırması özeti (KK10)

Betik `impl/T613/arac/metin-karsilastir.sh`: her ekranın `document.body.innerText`i (boşluk normalleştirilmiş) origin/main ("önce", 2026-12-12 01:46) ile PR head ("sonra", 2026-12-12 03:20, `8e713304` CSS'i) arasında karşılaştırıldı; 71 ekran × 3 genişlik (390 / 768 / 1280).

**Sonuç: eşit 213, fark 0, eksik 0.**

Güne bağlı metinli ekranlar (kalan gün, son gün; "önce" dökümü "sonra" ile aynı gün alındı): üye ve misafir sipariş sayfaları (`/siparis/2026-747UYW`, `/siparis/2026-LPQA8C`, `/siparis/2026-95JHKE`, misafir erişim bağlantısı, cayma, gecikme feshi), panel sipariş listesi ve ayrıntıları, panel ana sayfa, satış özeti.

Ortam notu: ilk koşuda `/sepet` ve `/odeme` (üç genişlik) fark verdi — yalnız iki sepet kaleminin sırası (Tabak ↔ Desen Paketi). Kök neden görüntü ortamının verisi: `T611/ortam/ek-veri.sql` iki kalemi aynı `created_at` (`now()`) ve rastgele `gen_random_uuid()` kimliğiyle ekler; sepet `OrderBy(CreatedAt).ThenBy(Id)` ile sıralandığından (`Carts.cs`) sıra her veritabanı kurulumunda rastgeledir. Yerel veritabanında Tabak kaleminin zamanı 1 ms geri alınıp "önce"nin kurulumundaki sıra verildi, iki ekran yeniden çekildi: eşit. Kod farkı değildir.
