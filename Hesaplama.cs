internal static partial class Program
{
    static double DesiHesapla(double en, double boy, double yukseklik)
    {
        return (en * boy * yukseklik) / 3000.0;
    }

    static string PaketSinifiBelirle(double desi, out decimal tabanUcreti)
    {
        // Karar, gösterim için yuvarlama yapılmadan önce verilir.
        if (desi < 5)
        {
            tabanUcreti = KucukTaban;
            return "Küçük";
        }
        if (desi <= 15)
        {
            tabanUcreti = OrtaTaban;
            return "Orta";
        }
        tabanUcreti = BuyukTaban;
        return "Büyük";
    }

    // Menü 2 ve 3 yalnızca hesap yapar, kayıtlara dokunmaz.
    static partial void DesiOnizle()
    {
        OlculeriOku(out double en, out double boy, out double yukseklik);
        double desi = DesiHesapla(en, boy, yukseklik);
        string sinif = PaketSinifiBelirle(desi, out decimal tabanUcreti);
        Console.WriteLine($"Desi: {desi} | Paket: {sinif} | Taban ücret: {tabanUcreti:F2} TL");
    }
}
