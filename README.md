# OpenCv
# 🚀 C# OpenCvSharp ile Gerçek Zamanlı Nesne Tanıma Uygulaması (WinForms)

Bu proje, C# programlama dili ve OpenCvSharp kütüphanesi kullanılarak geliştirilmiş, canlı kamera akışı üzerinde **Haar Cascade Sınıflandırıcı** ile gerçek zamanlı nesne tanıma (varsayılan: Yüz Tespiti) gerçekleştiren bir Windows Forms (WinForms) uygulamasıdır.

## 🎯 Proje Hakkında

Bu uygulama, görsel bir arayüz (UI) kullanarak Bilgisayarlı Görü (Computer Vision) projelerinin temel altyapısını kurmayı amaçlar.

### Kullanılan Yöntem

* **Yöntem:** **Haar Cascade Sınıflandırıcısı**
* **Avantajı:** Hızlı ve düşük işlem gücü gerektiren klasik bir yöntemdir. Özellikle yüz, göz gibi statik kalıpların tespitinde etkilidir.

## 🛠️ Gereksinimler

* **IDE:** Visual Studio 2019 veya üzeri
* **.NET Sürümü:** .NET Framework veya .NET (Core)
* **Kamera:** Bilgisayara bağlı çalışan bir kamera (dahili veya harici).

## 📦 Kurulum ve Çalıştırma Adımları

Projenin yerel makinenizde çalışması için aşağıdaki adımları takip edin:

### 1. NuGet Paketlerini Yükleme

Visual Studio'da Proje/Çözüm üzerine sağ tıklayarak veya Paket Yönetici Konsolu aracılığıyla aşağıdaki OpenCvSharp paketlerini yükleyin:

```bash

Install-Package OpenCvSharp4
Install-Package OpenCvSharp4.runtime.win
Install-Package OpenCvSharp4.Extensions
```
#### 2. Haar Cascade XML Dosyasını Ekleme (Zorunlu)
1. Tespit etmek istediğiniz nesneye ait XML dosyasını (örneğin: haarcascade_frontalface_default.xml) indirin.
2. Dosyayı projenizin ana dizinine kopyalayın ve Çözüm Gezgini'ne dahil edin.
3. Dosyaya tıklayarak Özellikler penceresini açın ve aşağıdaki ayarı yapın.
4. Çıktı Dizinine Kopyala (Copy to Output Directory): Daha yeniyse kopyala.

##### 3. Uygulamayı Başlatma
1. Projeyi Visual Studio'da çalıştırın (F5).
2. Arayüzdeki "Kamerayı Başlat/Durdur" butonuna tıklayın.
3. Kamera akışı başladıktan sonra, tespit edilen nesneler anlık olarak kırmızı dikdörtgenlerle çerçevelenecektir.












  


