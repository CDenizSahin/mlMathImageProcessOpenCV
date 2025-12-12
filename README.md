## Matematiksel İfade Tanıma (WinForms, Emgu CV + Tesseract)

Görüntüden metin okuyup içindeki basit matematiksel ifadeyi değerlendiren Windows Forms uygulaması.

### Özellikler
- Resim yükleme, kaydetme, temizleme.
- Gri tonlama, bulanıklaştırma, kenar tespiti, yüz tespiti (Emgu CV).
- Tesseract ile metin tanıma; tanınan metindeki basit matematiksel ifadeyi hesaplar.

### Gereksinimler
- .NET 9.0 SDK
- NuGet paketleri: `Emgu.CV`, `Emgu.CV.Bitmap`, `Emgu.CV.runtime.windows`, `Tesseract`
- Tesseract eğitim dosyası: `tessdata/eng.traineddata` (isteğe bağlı `tur.traineddata`)

### Kurulum
1) Paketleri indir: `dotnet restore`  
2) Derle: `dotnet build`  
3) OCR verisini kopyala: `MathExpressionRecognizer.App/bin/Debug/net9.0-windows/tessdata/eng.traineddata`  
   (Klasör yoksa oluşturun)

### Çalıştırma
- Terminal: `dotnet run --project MathExpressionRecognizer.App`  
  veya `MathExpressionRecognizer.App/bin/Debug/net9.0-windows/MathExpressionRecognizer.App.exe`

### Kullanım
- `Resim Yükle`: Görsel seç.  
- `Tanımla`: Metni oku, basit matematiksel ifadeyi hesapla ve sağda göster.  
- Menü: Gri tonlama, bulanıklaştırma, kenar tespiti, yüz tespiti.

### Dil değiştirme
- Türkçe için `tessdata/tur.traineddata` ekleyin.  
- `Form1.cs` içinde `TesseractEngine(..., "eng", ...)` satırını `"tur"` yapın.

### En iyi sonuç için
- Yüksek kontrastlı, sadece formül içeren küçük görseller kullanın.
- Bulanık görüntüleri önce gri tonlama + bulanıklaştırma ile iyileştirin.

### Sorun giderme
- **“eng.traineddata bulunamadı”**: `tessdata` klasörünü ve dosyayı exe’nin yanına koyun.  
- **“can't open/read file” uyarısı**: Dosya yolu hatalı veya OneDrive çevrimdışı; görseli yerel kısa bir yola (örn. `C:\temp\gorsel.png`) kopyalayın.  
- **Sonuç anlamsız**: Görsel gürültülü; daha temiz formül görseli deneyin veya dil kodunu değiştirin.

