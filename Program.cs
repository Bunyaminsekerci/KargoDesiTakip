// BLI 1117 - Programlama Temelleri
// Konu 5 - Kargo Desi ve Ücret Hesaplama Otomasyonu
using System;
using System.Globalization;
using System.Text;

internal static partial class Program
{
    // Aynı indisteki bütün alanlar aynı kargoya aittir.
    const int IlkKapasite = 10;
    static string[] takipNolari = new string[IlkKapasite];
    static string[] gondericiler = new string[IlkKapasite];
    static string[] alicilar = new string[IlkKapasite];
    static double[] enler = new double[IlkKapasite];
    static double[] boylar = new double[IlkKapasite];
    static double[] yukseklikler = new double[IlkKapasite];
    static double[] desiler = new double[IlkKapasite];
    static string[] paketSiniflari = new string[IlkKapasite];
    static int[] bolgeSayilari = new int[IlkKapasite];
    static decimal[] toplamUcretler = new decimal[IlkKapasite];
    static int kayitSayisi = 0;

    // Ödev için örnek tarife. Para hesaplarında decimal kullanılır.
    const decimal KucukTaban = 50m, OrtaTaban = 80m, BuyukTaban = 120m;
    const decimal IlkKademe = 10m, IkinciKademe = 15m, SonKademe = 20m;

    // Uygulamaları diğer dosyalarda olan metotlar.
    static partial void OrnekleriYukle();
    static partial void YeniKargoEkle();
    static partial void DesiOnizle();
    static partial void MesafeOnizle();
    static partial void SiraliListele();
    static partial void KargoAra();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        // Windows konsolunda Türkçe harflerin doğru okunması için.
        if (OperatingSystem.IsWindows() && !Console.IsInputRedirected)
            Console.InputEncoding = Encoding.Unicode;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        OrnekleriYukle();

        Console.WriteLine("KARGO DESİ VE ÜCRET HESAPLAMA OTOMASYONU");
        Console.WriteLine("5 örnek kayıt yüklendi. Kayıtlar yalnızca bu oturumda tutulur.");

        try
        {
            while (true)
            {
                Console.WriteLine("\n1) Yeni kargo kaydı ekle");
                Console.WriteLine("2) Desi, paket sınıfı ve taban ücreti hesapla");
                Console.WriteLine("3) Mesafe ek ücretini hesapla (özyinelemeli)");
                Console.WriteLine("4) Tüm kargoları ücrete göre artan sırada listele");
                Console.WriteLine("5) Takip no veya alıcı adına göre ara");
                Console.WriteLine("0) Çıkış");

                Console.Write("Seçiminiz: ");
                string? secim = Console.ReadLine();
                if (secim == null)
                    throw new OperationCanceledException();

                switch (secim.Trim())
                {
                    case "1": YeniKargoEkle(); break;
                    case "2": DesiOnizle(); break;
                    case "3": MesafeOnizle(); break;
                    case "4": SiraliListele(); break;
                    case "5": KargoAra(); break;
                    case "0":
                        Console.WriteLine("Program kapatıldı.");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim. 0 ile 5 arasında bir seçenek girin.");
                        break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Giriş akışı kapanırsa (ör. Linux'ta Ctrl+D) tekrar tekrar soru sorma.
            Console.WriteLine("\nGiriş sona erdi. Program kapatıldı.");
        }
    }
}
