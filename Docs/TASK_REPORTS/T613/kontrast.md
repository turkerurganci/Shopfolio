# T613 — kontrast tablosu (KK9)

Oranlar WCAG 2.x göreli parlaklık formülüyle betikle hesaplandı (`impl/T613/arac/kontrast.js`, 2026-12-12). Eşik: metin ≥ 4.5:1, büyük metin ve arayüz öğesi ≥ 3:1. Marka rengi üstündeki yazı rengini sunucu seçer (değişmeyen kural; açık sarıda koyu yazı). Üç marka renginin görüntüsü `impl/T613/goruntu/marka/{varsayilan,F5D90A,1B1F24}/` (ana sayfa, `/urun/kupa`, `/sepet`; 390 ve 1280) çekildi ve bakıldı: düğme, duyuru şeridi ve sepet sayacı yazısı üçünde de okunur. `--color-border-subtle` (`#e2e6eb`) yalnız süs kenarıdır (kartı gölge ve yüzey farkı ayırır; alan ya da denetim kenarı değildir), tabloya girmez.

| Ön plan | Zemin | Kullanım | Tür | Oran | Eşik | Sonuç |
|---|---|---|---|---|---|---|
| `#161a20` | `#ffffff` | Metin / kart yüzeyi | metin | 17.46:1 | 4.5:1 | ✓ |
| `#161a20` | `#f6f7f9` | Metin / sayfa yüzeyi | metin | 16.29:1 | 4.5:1 | ✓ |
| `#161a20` | `#f0f2f5` | Metin / ikincil yüzey | metin | 15.57:1 | 4.5:1 | ✓ |
| `#161a20` | `#e9ecf1` | Metin / üzerine gelme yüzeyi | metin | 14.74:1 | 4.5:1 | ✓ |
| `#161a20` | `#dde2e9` | Metin / basılı yüzey | metin | 13.41:1 | 4.5:1 | ✓ |
| `#161a20` | `#eceffc` | Metin / vurgu yüzeyi (etkin menü) | metin | 15.23:1 | 4.5:1 | ✓ |
| `#4a5360` | `#ffffff` | Soluk metin / kart yüzeyi | metin | 7.79:1 | 4.5:1 | ✓ |
| `#4a5360` | `#f6f7f9` | Soluk metin / sayfa yüzeyi | metin | 7.26:1 | 4.5:1 | ✓ |
| `#4a5360` | `#f0f2f5` | Soluk metin / ikincil yüzey | metin | 6.94:1 | 4.5:1 | ✓ |
| `#2f45b8` | `#ffffff` | Bağlantı, vurgu / kart yüzeyi | metin | 7.88:1 | 4.5:1 | ✓ |
| `#2f45b8` | `#f6f7f9` | Bağlantı, vurgu / sayfa yüzeyi | metin | 7.35:1 | 4.5:1 | ✓ |
| `#2f45b8` | `#f0f2f5` | Bağlantı / ikincil yüzey | metin | 7.03:1 | 4.5:1 | ✓ |
| `#2f45b8` | `#eceffc` | Vurgu metni / vurgu yüzeyi | metin | 6.88:1 | 4.5:1 | ✓ |
| `#233693` | `#ffffff` | Bağlantı üzerine gelme / kart yüzeyi | metin | 10.39:1 | 4.5:1 | ✓ |
| `#233693` | `#eceffc` | Etkin menü metni / vurgu yüzeyi | metin | 9.07:1 | 4.5:1 | ✓ |
| `#ffffff` | `#2f45b8` | Beyaz metin / vurgu zemini | metin | 7.88:1 | 4.5:1 | ✓ |
| `#ffffff` | `#161a20` | Birincil düğme metni / koyu zemin | metin | 17.46:1 | 4.5:1 | ✓ |
| `#2f45b8` | `#ffffff` | Odak halkası / kart yüzeyi | arayüz | 7.88:1 | 3:1 | ✓ |
| `#2f45b8` | `#f6f7f9` | Odak halkası / sayfa yüzeyi | arayüz | 7.35:1 | 3:1 | ✓ |
| `#747d8a` | `#ffffff` | Güçlü kenar (alan, onay kutusu) / kart yüzeyi | arayüz | 4.16:1 | 3:1 | ✓ |
| `#747d8a` | `#f6f7f9` | Güçlü kenar / sayfa yüzeyi | arayüz | 3.88:1 | 3:1 | ✓ |
| `#2f45b8` | `#eceffc` | Etkin menü işareti / vurgu yüzeyi | arayüz | 6.88:1 | 3:1 | ✓ |
| `#ffffff` | `#1a56db` | Marka (ürün varsayılanı `#1A56DB`, alan boş) düğme metni | metin | 6.18:1 | 4.5:1 | ✓ |
| `#ffffff` | `#b5452f` | Marka (demo `#B5452F`) düğme metni | metin | 5.44:1 | 4.5:1 | ✓ |
| `#000000` | `#f5d90a` | Marka `#f5d90a` düğme metni | metin | 14.81:1 | 4.5:1 | ✓ |
| `#ffffff` | `#1b1f24` | Marka `#1b1f24` düğme metni | metin | 16.56:1 | 4.5:1 | ✓ |

Toplam 26 çift, eşik altı 0.
