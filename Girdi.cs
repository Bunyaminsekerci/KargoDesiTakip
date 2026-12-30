using System.Globalization;

internal static partial class Program
{
    static string SatirOku(string soru)
    {
        Console.Write(soru);
        string? satir = Console.ReadLine();
        if (satir == null)
            throw new OperationCanceledException();
        return satir.Trim();
    }

    static string MetinOku(string soru)
    {
        while (true)
        {
            string metin = SatirOku(soru);
            if (metin.Length > 0)
                return metin;
            Console.WriteLine("Bu alan boş bırakılamaz.");
        }
    }

    static double OlcuOku(string soru)
    {
        while (true)
        {
            // Hem 12,5 hem 12.5 geçerlidir. Binlik ayraç kabul edilmez.
            string giris = SatirOku(soru).Replace(',', '.');
            bool gecerli = double.TryParse(giris, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double olcu);

            if (gecerli && double.IsFinite(olcu) && olcu > 0)
                return olcu;
            Console.WriteLine("Ölçü sıfırdan büyük, sonlu bir sayı olmalıdır.");
        }
    }

    static int BolgeOku()
    {
        while (true)
        {
            string giris = SatirOku("Aktarma bölgesi sayısı: ");
            if (int.TryParse(giris, out int sayi) && sayi > 0)
                return sayi;
            Console.WriteLine("Bölge sayısı sıfırdan büyük bir tam sayı olmalıdır.");
        }
    }

    static void OlculeriOku(out double en, out double boy, out double yukseklik)
    {
        while (true)
        {
            en = OlcuOku("En (cm): ");
            boy = OlcuOku("Boy (cm): ");
            yukseklik = OlcuOku("Yükseklik (cm): ");
            double desi = DesiHesapla(en, boy, yukseklik);

            // Çok büyük veya çok küçük çarpımlar geçersiz bir sonuç verebilir.
            if (double.IsFinite(desi) && desi > 0)
                return;
            Console.WriteLine("Desi hesaplanamadı. Üç ölçüyü yeniden girin.");
        }
    }
}
