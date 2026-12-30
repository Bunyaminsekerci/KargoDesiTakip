# KargoDesiTakip

BLI 1117 Programlama Temelleri, Konu 5: Kargo Desi ve Ücret Hesaplama Otomasyonu (C# / .NET 8 konsol).
Kargo kaydı, desi ve paket sınıfı hesabı, kademeli mesafe ek ücreti, ücrete göre sıralama ve arama yapar. Veriler yalnızca bellekte tutulur.

## Kullanılan C# konuları
Sabitler ve `decimal`, paralel diziler ve `Array.Resize`, `if` / `switch`, döngüler, `TryParse`, `out` parametreli metotlar, özyineleme, `Array.Sort`, string metotları, `partial class`.

## Çalıştırma
**Windows:** `KargoDesiTakip.sln` dosyasını Visual Studio 2022 ile açıp F5. PowerShell:

    dotnet run --project KargoDesiTakip.csproj

**Linux** (.NET 8 SDK ve ICU gerekir):

    dotnet run --project KargoDesiTakip.csproj

## Örnek test girdisi
Menü `2`, En `30`, Boy `20`, Yükseklik `10` → desi 2, Küçük, 50,00 TL.

## Ekip
| Öğrenci No | Ad Soyad | GitHub |
|---|---|---|
| 2518009050 | Bünyamin Yılan | Bunyaminsekerci |
| 2518009043 | Azim Buluttekin | CodeAboutThat |
