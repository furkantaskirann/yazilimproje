*# Knife Hit - Unity Script Arşivi 🔪🍊*



*Bu depo, Unity ile geliştirilen 2D bir \*\*Knife Hit\*\* oyununun temel mekaniklerini, sistem yöneticilerini ve nesne etkileşimlerini içeren C# scriptlerini (kodlarını) barındırır. Proje, Unity standartlarına uygun ve modüler bir klasör yapısıyla düzenlenmiştir.*



*## 📂 Proje Klasör Yapısı*



*\* \*\*Managers/\*\*: Oyun akışı, seviye ilerlemesi, skor (meteor/portakal) takibi ve menü yönetimini sağlayan ana sistemler.*

*\* \*\*Knife/\*\*: Bıçağın fırlatılması, sahnedeki hareketi ve çarptığı nesnelere göre (mayın, portakal, eski bıçaklar) tetiklenen çarpışma mantığı.*

*\* \*\*Objects/\*\*: Hedef tahtasının rastgele yönlerde dönmesini sağlayan script ve vurulabilir dinamik nesneler (Portakal, Mayın).*



*## 🚀 Öne Çıkan Özellikler*

*\* \*\*Kalıcı Skor \& Seviye Sistemi\*\*: `PlayerPrefs` kullanılarak oyuncunun seviyesi ve topladığı meteor miktarı hafızada tutulur.*

*\* \*\*Yeni Nesil Input System\*\*: Fare/dokunma kontrolleri için Unity'nin yeni `InputSystem` kütüphanesi entegre edilmiştir.*

*\* \*\*Dinamik Zorluk\*\*: Seviye ilerledikçe hedef tahtasına fırlatılması gereken bıçak sayısı otomatik olarak artar.*

*\* \*\*Şans Faktörü \& Engeller\*\*: 3. seviyeden itibaren hedef üzerinde rastgele olasılıklarla ödül (portakal) veya ceza (mayın) nesneleri belirir.*



*## 🛠️ Kurulum ve Kullanım*

*Bu kodları kendi Unity projenize dahil etmek için:*

*1. Depodaki klasörleri bilgisayarınıza indirin.*

*2. Unity projenizin `Assets/` klasörü altına kopyalayın.*

*3. İlgili scriptleri sahnenizdeki GameObject'lere (GameManager, Knife Prefab, Target vb.) tanımlayın.*

