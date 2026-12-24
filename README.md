![Oyunlar Menüsü tanıtım görseli](Oyunlar-Menusu-Tanitim-Gorseli.png)

[⬇️ Windows için ücretsiz indir](https://github.com/ylmzDEV0/Oyunlar-Menusu/releases/latest) · [🎬 Tanıtım videosu](https://github.com/ylmzDEV0/Oyunlar-Menusu/releases/download/v2.0.0/Oyunlar-Menusu-Tanitim-Son.mp4)

**English** — Oyunlar Menüsü is a free Windows game library for browsing and launching Steam and Epic games. Filter by genre, search, favorite games and customize covers. Some games may need to be added manually. Online cover lookup is optional.

# Oyunlar Menüsü

Windows için koyu temalı, kapaklı bir oyun kütüphanesi. Steam ve Epic oyunlarını tek ekranda görüntüle, türlere göre filtrele ve oyunlarını başlat.

## İndir ve çalıştır

1. [Son sürümü indir](https://github.com/ylmzDEV0/Oyunlar-Menusu/releases/latest).
2. **Oyunlar-Menusu-Son.zip** dosyasını indirip bir klasöre ayıkla.
3. **Oyunlar Menüsü.exe** dosyasını aç. İlk açılışta çevrimiçi kapak ve tür bilgisini isteğe bağlı olarak açabilirsin.
4. **Yenile** ile kurulu oyunları tekrar tara. Bulunmayan oyunlar için **Oyun ekle** ile .exe, .lnk veya .url seç.

Windows 10/11 ve .NET Framework 4.8 önerilir. Oyunlar pakete dahil değildir. Kurulum gerektirmez.

## Özellikler

- Steam ve Epic kayıtları, masaüstü ve Başlat menüsündeki uygun kısayollar taranır.
- Kapaklar Steam mağazası üzerinden eşleştirilir. Kapak bulunmazsa **Kapak bul**, **Kapak değiştir** veya sağ tıktaki **Steam kapak numarası gir** seçeneklerini kullan.
- Co-op, FPS, yarış ve diğer türler, kaynak filtresi, arama, favoriler ve son oynananlar.
- Steam arkadaşları, Epic başlatıcısı, oyun konumu ve bağlantı düzenleme.
- **Menüden kaldır** oyunu gizler. Gizlenenler bölümünden geri getirebilirsin. Oyun dosyaları silinmez.
- Ctrl+F arama, F5 yenileme, F11 tam ekran.

## Bilmen gerekenler

Otomatik algılama her oyunu bulamayabilir. Özellikle özel kurulumlar için oyun veya kısayol eklemek gerekebilir. Çevrimiçi bilgi açıkken oyun adları veya Steam kimlikleri Steam mağazasına gönderilir. Eşleşme bulunmazsa yerel bir görsel seçebilirsin. Epic arkadaş panelini Epic Games başlatıcısında açman gerekir.

Eski menüden geçiyorsan kapalıyken `veri.json` ve `Kapaklar` klasörünü yeni klasöre kopyalayabilirsin. Kayıtlar uygulamanın bulunduğu klasörde tutulur.

## Kaynak kod

C# ve Windows Forms kullanılır. `Derle.ps1` dört uygulama kaynak dosyasını ve uygulama simgesini kullanarak exe üretir. `IconMaker.cs` simgenin üretim kaynağıdır. Tanıtım videosundaki oyunlar örnek veridir.
