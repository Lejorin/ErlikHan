# İlerleme

| Adım | İçerik | Durum |
|---|---|---|
| 1 | Proje ayarları, oyuncu kontrolcüsü, test odası | Tamam |
| 1b | Cinemachine kamera, oda sınırları, sarsıntı, parallax | Tamam |
| 2 | Animasyon sistemi (iki form, Override Controller) | Tamam |
| 3 | Oda geçişi, checkpoint, düşmanlar, kazık alanları | Tamam |
| 4 | Diyalog, tüccar, halk, kılıcın alınması, Bölüm 1 sahnesi | Hazır, **senin denemeni bekliyor** |
| 5 | Boss: 3 evre, kazıklardan iyileşme | Başlanmadı |
| 6 | Uyanış, geçit, iki son | Başlanmadı |
| 7 | Ana menü, ses yerleri, cila | Başlanmadı |

## Öbür bilgisayarda kurulum

1. **Unity sürümü:** Unity Hub'dan **Unity 6.3 LTS** kur. Kod 2022.3 LTS'e göre de yazıldı.
2. **Proje:** Hub > New project > **Universal 2D** (2022.3'te adı "2D (URP)"). "Built-in" yazan şablonu seçme.
3. **Kopyalama:** Proje açıldıktan sonra Unity'yi kapat. Buradaki `Assets` klasörünü yeni projenin klasörüne kopyala ve birleştirmeyi onayla.
4. Projeyi yeniden aç, derlemenin bitmesini bekle. Üst menüde **Tools > Kibir** görünmeli.
   - Görünmüyorsa Console'daki ilk kırmızı hatayı bana gönder. "Safe Mode" sorarsa **Ignore** de ve yine hatayı gönder.
5. **Tools > Kibir > Setup Project**'e tıkla.
6. "Şimdi yeniden başlat" sorusunu onayla. Girdi ayarı eski Input Manager'a çevriliyor; yeniden başlamadan tuşlar çalışmaz.
7. Unity açılınca `Assets/Scenes/TestRoom` sahnesini aç, Game penceresinin oranını **Full HD (1920x1080)** yap, Play'e bas.

**Gereken paket:** Cinemachine **3.1.8** (`Packages/manifest.json` içinde, Unity kendisi indirir). 2.x sürümü bu kodla derlenmez. Bunun dışında yalnızca `UnityEditor.U2D.Sprites` bulunamadı hatası çıkarsa: Window > Package Manager > Unity Registry > **2D Sprite** > Install.

## 1. adımda denenecekler

| Tuş | İş |
|---|---|
| A/D veya ok tuşları | Yürüme |
| Shift (basılı) | Koşma. Havadayken basmak etkisizdir |
| Space, W, yukarı ok | Zıplama (basılı tutunca yükselir) |
| J, X, sol tık | Saldırı |
| E | Konuşma başlatma ve ilerletme (Space de ilerletir) |

- [ ] Kısa ve uzun basınca zıplama yüksekliği farklı mı? His iyi mi?
- [ ] Basamak > orta platform > üst platform yolu çıkılıyor mu?
- [ ] Dikenli çukurun üstünden atlanıyor mu?
- [ ] Dikende saniyede 20 can gidiyor, oyuncu savruluyor ve yanıp sönüyor mu?
- [ ] Can bitince 1 sn sonra başlangıca dönüyor mu?
- [ ] Turuncu kukla 2 vuruşta kaybolup geri geliyor mu?
- [ ] Can barı en üstteki ince şeritte mi, hasarla birlikte azalıyor mu, görüntü net mi?

**His ayarları:** `Assets/Prefabs/Player` prefab'i > **Player Movement** (`Walk Speed` 6, `Run Speed` 9, `Jump Height`, `Time To Apex`, coyote, buffer), **Player Attack** (süreler, vuruş alanı), **Player Health** (toplam can, savrulma). `Jump Height` tile cinsindendir: 3.25, 3 tile'lık engele rahat çıkar.

## Kamera

Denenecekler (önce **Setup Project > Yeniden oluştur**):

- [ ] Oda 1'de sağa yürüyünce kamera yumuşakça kayıyor, oda kenarlarında duruyor mu?
- [ ] Sağdaki kapıdan Oda 2'ye geçince kamera kısa bir geçişle kayıyor mu?
- [ ] Oda 2'de (2 ekran yüksek kule) tırmanırken ve düşerken kamera yukarı aşağı takip ediyor mu?
- [ ] Oda 2'de ölünce kamera geçiş yapmadan başa dönüyor mu?
- [ ] Koşarken oyuncu veya zemin titriyor mu?
- [ ] Hasar alınca ekran hafifçe sarsılıyor mu?

| Ayar | Yeri |
|---|---|
| Takip yumuşaklığı, dead zone | `Player Camera` > Cinemachine Position Composer (`Damping`, `Dead Zone`) |
| Oda geçiş süresi | `Player Camera` > Room Camera > `Transition Time` |
| Hasar sarsıntısı | `Player` prefab'i > Player Hurt Shake (`Force`), Cinemachine Impulse Source (süre, biçim) |
| Parallax | Katman objesi > Parallax Layer > `Follow` (1 = kameraya yapışık, 0 = dünyada sabit) |

- **Yeni oda:** `SceneBuilder.cs` içindeki haritaya ekle ya da `Room 2` objesini çoğaltıp noktalarını düzenle. Sınır ekrandan (20 x 11.25 birim) en az 0.01 birim büyük olmalı; tam eşit olursa Cinemachine kamerayı odanın ortasında dondurur.
- **Dikey kayma:** Oda ekrandan (11 satır) yüksekse kamera kendiliğinden yukarı aşağı da kayar. Haritaya satır eklemek yeterli. Dikey dead zone geniştir (`Dead Zone Size Y` = 0.35), yoksa kamera her zıplamada sallanır.
- **Confiner Damping'i elle değiştirme:** Geçiş sırasında Room Camera yönetiyor, değerin üzerine yazılır.
- **Boss ve kılıç uyanışı sarsıntısı:** Objeye bir Cinemachine Impulse Source ekleyip `GenerateImpulseWithForce(güç)` çağırmak yeterli, kamera zaten dinliyor. Uyanışta zaman yavaşlayacağı için orada `CinemachineImpulseManager.Instance.IgnoreTimeScale` açılacak.

## Animasyonlar

Denenecekler (önce **Setup Project > Yeniden oluştur**). Yer tutucularda beldeki nokta sayısı kare numarasıdır.

- [ ] Dururken, yürürken, Shift ile koşarken, zıplarken, düşerken, vururken, hasar alınca ve ölünce animasyon değişiyor mu?
- [ ] **1** beyaz, **2** mavi form, **3** special animasyonu (sadece test odasında)
- [ ] Mavi formda yere inince kıvılcım karesi görünüyor mu?

- **Form değiştirmek:** `playerAnimator.SetForm(PlayerForm.Blue);`  Kılıç uyanışı ve yükselme için: `playerAnimator.PlaySpecial(süre);`
- **Hız ve tekrar:** `Assets/Editor/PlayerAnimations.cs` içindeki tablo, sonra **Reimport Sprites**. Clip'leri Animation penceresinde elle değiştirme, Reimport üzerine yazar.
- **Saldırı hızı:** 12 fps, Player Attack'taki 0.083 sn'lik sürelerle eşleşir. Birini değiştirirsen diğerini de değiştir, yoksa vuruş çizimle aynı anda işlemez.
- **Yeni şerit:** `white_walk.png` ve `white_run.png` (6 kare, 576x64), `blue_walk.png` (4 kare, 384x64). `*_run` artık Shift ile koşmada oynar.
- **Zıplama mesafesi:** yürürken yaklaşık 6, koşarken 9,5 tile. Oda çizerken çukurları buna göre ayarla.
- **blue_jump'ın son karesi** iniş kıvılcımı olduğu için ayrı bir `land` animasyonuna ayrılır, zıplarken oynamaz.
- **white_die** normal ölümde de oynar, sadece Fedakârlık Sonu'nda değil.
- Controller'da geçiş oku yoktur; hangi animasyonun oynayacağını `PlayerAnimator.cs` seçer.

## Düşmanlar, kazıklar, checkpoint

Denenecekler (önce **Setup Project > Yeniden oluştur**):

- [ ] Oda 1'deki kırmızı düşman ileri geri yürüyor, çukurda dönüyor, 2 vuruşta ölüyor mu?
- [ ] Oda 2'deki yeşil uçan düşman yaklaşınca peşine düşüyor, 1 vuruşta ölüyor mu?
- [ ] Oda 1'in sağındaki kazığın sarı alanında saniyede 20 can gidiyor mu? Yandaki platformdan üstünden atlanıyor mu?
- [ ] Oda 2'de ölünce Oda 2'nin girişinden mi başlıyor, ölen düşmanlar geri geliyor mu?

| Ayar | Yeri |
|---|---|
| Yürüyen düşman | `EnemyWalker` prefab'i (`Speed`, `Max Health`, Contact Damage > `Damage`) |
| Uçan düşman | `EnemyFlyer` prefab'i (`Speed`, `Sight Range`) |
| Büyü alanı | `MagicZone` prefab'i (Contact Damage > `Damage`) |

Oda haritası harfleri (`SceneBuilder.cs`): `W` yürüyen, `F` uçan düşman, `C` checkpoint, `K` kazık, `M` büyü sızdıran kazık.
Odalar arası fade yok; onun yerine kamera kayarak geçiyor.

## Diyaloglar ve NPC'ler

Denenecekler (**Setup Project > Yeniden oluştur**, sonra `Assets/Scenes/Chapter1`):

- [ ] Tüccara yaklaşınca konuşma kendiliğinden açılıyor, yazılar kutuya sığıyor, Türkçe harfler doğru mu?
- [ ] Konuşmadan önce J vurmuyor, sonra vuruyor mu?
- [ ] Tüccarın ve köylünün yanında E işareti çıkıyor, E ile konuşuluyor mu?
- [ ] Üç oda baştan sona geçiliyor mu, zorluk nasıl?

- **Metni değiştirmek:** `Assets/Dialogues` içindeki dosyaya tıkla, Inspector'da düzenle. Setup bu dosyalara bir daha dokunmaz ("Yeniden oluştur" dahil).
- **Yeni konuşma:** Project penceresinde sağ tık > Create > Kibir > Dialogue. Sahnedeki NPC'nin `Dialogue` alanına sürükle. Anlatım satırında konuşan adını boş bırak.
- **Tüccar** ilk seferde tuş beklemeden konuşur ve üstünden atlanamaz, yoksa oyuncu kılıçsız ilerleyebilirdi. Kapatmak için `Merchant` prefab'i > Npc > `Talks First`.
- Konuşurken oyuncu hareket etmez ve hasar almaz. Yazı hızı: `Dialogue Box` > `Characters Per Second`.
- Tüccarın peçesini açması 5. adımda, boss odasının girişinde yapılacak.
- Bölüm 1 şimdilik duvarla bitiyor. Sahneler arası geçiş 6. adımda, Intro'daki düşüşle birlikte bağlanacak.

## Çizimleri takma

1. PNG'yi **aynı isimle** ilgili klasördeki yer tutucunun üzerine kopyala. `.meta` dosyasını silme.
2. **Tools > Kibir > Reimport Sprites**'a tıkla. Point, sıkıştırmasız ve PPU 32 ayarları ile 96x64 dilimleme kendiliğinden yapılır, animasyonlar yeni karelere bağlanır.

| Dosya (`Assets/Sprites/` altında) | Boyut |
|---|---|
| `Player/white_*.png`, `Player/blue_*.png` | 96 x kare sayısı, yükseklik 64. Karakter **sağa** bakar, ayaklar en altta |
| `Tiles/under_ground.png`, `Tiles/sky_ground.png` (sol uç, 16 orta, sağ uç; yüzey en üstte) | 576x64 |
| `Tiles/under_body.png`, `Tiles/sky_body.png` (dikişsiz dolgu) | 64x64 |
| `Tiles/tile_hazard.png` (lav) | 32x32 |
| `Decor/under_*.png`, `Decor/sky_*.png` (süsler, ayakları en altta) | serbest |
| `Backgrounds/under_bg_base.png`, `sky_bg_base.png` (kameraya yapışık) | 640x360 |
| `Backgrounds/*_bg_far.png`, `*_bg_near.png` (saydam, sağ-sol kenarı birleşmeli) | 640x360 |
| `UI/health_bar_frame.png` (çerçeve) | 104x8 |
| `UI/health_bar_fill.png` (doluluk, çerçevenin 2 px içinde) | 100x4 |
| `Enemies/enemy_walker.png`, `Enemies/enemy_flyer.png` (sağa bakar, tek kare) | 32x32 |
| `Npc/merchant_veiled.png`, `Npc/villager.png` (sağa bakar, tek kare) | 32x64 |
| `World/stake.png` (üst üste dizilir, alt ve üst kenarı birleşmeli) | 64x64 |
| `World/magic_zone.png` | 96x96 |
| `Enemies/training_dummy.png` | Sadece test için, çizmeye gerek yok (`Effects/slash.png` artık kullanılmıyor, silebilirsin) |

Kare sayısı listeden farklıysa dosyadaki sayı kullanılır ve Console'da uyarı çıkar. Liste: `Assets/Editor/PlayerStrips.cs`.

## Teknik kararlar

- **Yazılar: yerleşik UI Text** (TextMeshPro değil). TMP ayrıca "Import TMP Essentials" adımı ister, varsayılan fontunda Türkçe harfler eksik kalabilir.
- **Setup Project her adımda büyüyecek.** Şu an yalnızca 1. adımın içeriğini kurar: 2 odalı TestRoom sahnesi, kamera ve Player, TrainingDummy ve Hazard prefab'leri. Diğer sahneler, prefab'ler ve Animator'lar kendi adımlarında eklenecek.
- **Setup'ı tekrar çalıştırmak:** "Koru" sadece eksikleri tamamlar. "Yeniden oluştur" sahne ve prefab'leri sıfırlar, elle yapılan değişiklikler gider. Çizimlere ikisi de dokunmaz.
- **Ekran:** 640x360 görüntü ekrana sığdırılır. 720p, 1080p, 1440p ve 4K'da tam kat olduğu için nettir; 1366x768 gibi ekranlarda hafif yumuşar.
- **Odalar** `Assets/Editor/SceneBuilder.cs` içindeki metin haritalarından üretilir, sonra Tile Palette ile elle de boyanabilir.

## Nasıl kontrol edildi

Projenin geçici bir kopyasında gerçek Unity 6.3 (6000.3.31f1) çalıştırıldı: kurulum menüsü, Reimport, animasyonlar, gerçek fizik, kamera ve sarsıntı (33 kontrol, hepsi geçti). Tuşları test kodu verdi; gerçek klavyeyle his ve görüntü senin denemende belli olacak. Sonradan eklenen Shift ile koşma, düşmanlar, kazıklar ve checkpoint gerçek DLL'lerle derlendi ve simülasyonda denendi (138 kontrol; Bölüm 1 baştan sona oynatıldı), gerçek Unity'de henüz denenmedi.
## Alınan kararlar

- **Kalp yerine can barı:** Oyuncunun canı 100. Test odasındaki diken 20 vurur (beş vuruşta ölüm). Barda 1 piksel = 1 can.
- **Uyanış (6. adımda yapılacak):** Boss savaşında can **%10'un altına** ilk düştüğünde bir kez tetiklenir.
  - Uyanıştan önceki öldürücü vuruş oyuncuyu öldürmez, uyanışı başlatır. Yoksa 20'lik bir vuruş canı 20'den 0'a indirir ve uyanış hiç görülmezdi.
  - Uyanışta can dolmaz. Uyanmış kılıcın her vuruşu az miktarda can götürür, can 1'in altına inmez.
  - Eşik ve vuruş bedeli inspector'dan ayarlanabilecek.

## Gelen çizimler

Orijinaller `Gelen` klasöründe durur (Unity görmez). İki sayfa kesildi, arka planları temizlendi, 640x360 oranına indirildi:

- **Alt dünya:** TestRoom'un zemini, platformları, lavı, süsleri ve arka planı.
- **Gök:** yeni **Intro** sahnesi (mavi form, saldırı kapalı). Sonundaki düşüş 6. adımda eklenecek. `sky_portal` Kaçış Sonu'ndaki geçit için ayrıldı.
- **Kazık:** alt dünya sütununun taşından, altın büyü çatlaklı olarak yapıldı (gök asset'i kırmızı dünyada sırıtıyordu); ayrı bir kazık çizimi gelirse `World/stake.png` üzerine kopyalanır.
- **Beyaz Erlik (geçici tasarım):** `Gelen/erlik_yuruyus.png` sheet'inden (6 kare yürüyüş). Sadece `white_walk` orijinal çizimdir; koşma, duruş, zıplama, düşme, saldırı, hasar, ölüm ve special aynı karelerden eğilerek türetildi. Gerçekleri çizilince aynı isimle üzerine kopyalanır.
- **Çizimi beklenenler:** Erlik'in mavi formu ve diğer hareketleri, yürüyen ve uçan düşman, tüccar, halk, boss, çocuklar.

Süs eklemek: `SceneBuilder.cs` içinde odanın sonuna `.With("under_tree_a", x, y)`. Zemin ve duvarlar haritadaki `#` harflerine göre kendiliğinden doğru parçayı seçer. Eski yer tutucular (`bg_base`, `bg_parallax_*`, `tile_ground`) artık kullanılmıyor, silinebilir.
