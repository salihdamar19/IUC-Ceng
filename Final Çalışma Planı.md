# Final Çalışma Planı (2. sınıf, Güz 2026-2027)

## Sınavlar

| Gün | Saat | Ders | Salon |
|---|---|---|---|
| Pzt 21 Aralık | 14.00-15.15 | Devreler ve Sistemler | K-B03 / K-B07 |
| Çar 23 Aralık | 14.00-15.15 | Lojik Devre Tasarımı | K-B03 / K-Z06 |
| Pzt 28 Aralık | 15.20-16.35 | Nesneye Yönelik Programlama | K-B03 / K-B07 |
| Sal 29 Aralık | 14.00-15.15 | Olasılık Teorisi ve İstatistik | K-B04 |
| Çar 30 Aralık | 11.10-12.25 | Differential Equations | K-B01 / K-Z06 |
| Per 31 Aralık | 11.10-12.25 | Veri Yapıları | K-B01 / K-Z06 |

Alttan ya da üstten aldığın ders varsa bu tabloda yok, ayrıca ekle.

**Planın mantığı:** 28-31 Aralık'ta dört gün üst üste sınav var. O hafta yeni konu öğrenecek vakit yok, sadece tekrar var. Dört dersin asıl çalışması 23 Aralık akşamı ile 27 Aralık arasında bitmeli.

## Devreler: bu akşam ve yarın sabah

| Zaman | Konu | Kaynak |
|---|---|---|
| 20.15-21.30 | Thévenin, Norton, maksimum güç | DS5, DS-S2.jpg |
| 21.40-22.20 | Op-amp | DS6 |
| 22.30-23.00 | Kondansatör ve endüktans | DS7 |
| 23.00-00.15 | RL ve RC devreleri (6 adım) | DS8, DS9 |
| 00.30 | Uyku | |
| 08.00-09.00 | Diyot: seri/paralel, doğrultucu, zener | DS10 |
| 09.00-09.45 | BJT, JFET, MOSFET: formüller ve farklar | DS11 |
| 10.00-11.15 | Süre tutarak karışık soru | hepsi |
| 11.15-12.00 | Yanlışlar, düğüm/çevre hatırlatma, formüller | DS4 |

Vakit yetmezse öncelik sırası: Thévenin > RL/RC > op-amp > diyot > transistör.
Bu sıra tahmin: "final" klasöründe DS5-DS11 var ve hocanın çözdüğü DS-S2 soruları Thévenin + maksimum güç.

## Gün gün

| Gün | Sabah | Öğleden sonra | Akşam |
|---|---|---|---|
| Paz 20 | | | Devreler |
| Pzt 21 | Devreler tekrar | **14.00 Devreler** | Lojik: flip-flop'lar, uyarma tabloları (2 sa) |
| Sal 22 | Lojik: Moore/Mealy, durum tablosu | Lojik: sayıcılar, shift register | Lojik: MUX, decoder, PAL + çıkmış final |
| Çar 23 | Lojik: ikinci çıkmış final, yanlışlar | **14.00 Lojik** | Diferansiyel: 1. mertebe tekrar (2 sa) |
| Per 24 | Diferansiyel: vize sonrası konular | Veri Yapıları: ağaç, BST, AVL | Veri Yapıları: heap |
| Cum 25 | | NYP: tasarım kalıpları, SOLID, clean code | NYP: EF Core, LINQ |
| Cmt 26 | NYP: async, Web API, Repository, katmanlı mimari | Olasılık: Bölüm 5-6, Veri Yapıları: BST, AVL | Diferansiyel: vize tekrarı |
| Paz 27 | Diferansiyel: Wronskian, sabit katsayılı, özel çözüm, parametrelerin değişimi | Olasılık: Bölüm 7-8, formül kâğıdı | NYP: vaka sorusu + UML |
| Pzt 28 | NYP tekrar | **15.20 NYP** | Olasılık: karışık soru, Diferansiyel: Laplace |
| Sal 29 | Olasılık: formül kâğıdı, Z tablosu | **14.00 Olasılık** | Diferansiyel: eski sınav tarzı soru |
| Çar 30 | **11.10 Diferansiyel** | Veri Yapıları: Dijkstra, hash, min heap | Veri Yapıları: çıkmış final, süreli |
| Per 31 | **11.10 Veri Yapıları** | Bitti | |

## Ders ders: ne çıkıyor, ne eksik

**Lojik.** Eldeki çıkmış finallerde şunlar var: Moore/Mealy dizi algılama, T flip-flop analizi, shift register tablosu, sayıcı tasarımı, MUX/decoder ile devre, PAL.
- Flip-flop ve sayıcı sunumu (pptx) Devreler'in "final" klasöründe duruyor, Lojik'e ait.
- Eksik: shift register ve PAL için ders notu bulamadım.

**NYP.** Vizede hoca vaka ve kod yorumu soruyordu: %70 teori, %30 lab, açık not. Finalde de böyle mi, duyuruya bak.
- Eksik: 8-14. hafta sunumları (EF Core, LINQ, async, Web API, mimari).

**Olasılık.** Vizede 1 yaprak formül kâğıdı, hesap makinesi ve Z tablosu serbestti. Z tablosu finalde de kullanılacak.
- Eksik: Bölüm 8'den sonrası işlendiyse notları.

**Diferansiyel.** Konu listesi geldi (`Diff Denklemler/vize sonrasi.txt.txt`). Çalışma sırası:
1. Vize tekrarı: ayrılabilir, homojen (y = ux), lineer, tam (exact), Bernoulli. Hoca genel çözümün yanında **tekil çözümü** de soruyor (2022, 2023, 2025).
2. Lineer homojen denklemler, süperpozisyon, Wronskian
3. Sabit katsayılı homojen denklemler
4. Özel çözüm (belirsiz katsayılar)
5. Parametrelerin değişimi
6. Laplace dönüşümü
- Eksik: ders notu ve çıkmış final. Klasörde sadece vizeler var (2022, 2023, 2025 ve 2025'in çözümü).

**Veri Yapıları.** Geçen yılın finali: AVL ekleme + inorder (20), Dijkstra + komşuluk matrisi (20), BST'de recursive find_min (20), hash + min heap kodu (40). Python serbestti.
- Eksik: hash notu.

## Yapılacaklar

- [ ] Devreler: hesap makinesini çantaya koy, formül kâğıdı serbest mi sor
- [x] Diferansiyel vize sonrası konu listesi
- [ ] Diferansiyel ders notu ya da çıkmış final bul, sınavda Laplace tablosu verilecek mi sor
- [ ] En geç 25 Aralık: NYP 8-14. hafta sunumlarını indir
- [ ] En geç 25 Aralık: Olasılık Bölüm 8 sonrası ve Veri Yapıları hash notlarını bul
- [ ] Olasılık Z tablosunu bul
