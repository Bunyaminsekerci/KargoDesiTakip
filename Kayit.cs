internal static partial class Program
{
    static void KapasiteyiKontrolEt()
    {
        if (kayitSayisi < takipNolari.Length)
            return;

        // Yer bitince tüm dizileri, eski kayıtları koruyarak birlikte büyüt.
        int kapasite = takipNolari.Length * 2;
        Array.Resize(ref takipNolari, kapasite);
        Array.Resize(ref gondericiler, kapasite);
        Array.Resize(ref alicilar, kapasite);
        Array.Resize(ref enler, kapasite);
        Array.Resize(ref boylar, kapasite);
        Array.Resize(ref yukseklikler, kapasite);
        Array.Resize(ref desiler, kapasite);
        Array.Resize(ref paketSiniflari, kapasite);
        Array.Resize(ref bolgeSayilari, kapasite);
        Array.Resize(ref toplamUcretler, kapasite);
    }

    static void Kaydet(string gonderici, string alici, double en, double boy,
                       double yukseklik, int bolge)
    {
        KapasiteyiKontrolEt();
        int i = kayitSayisi;
        double desi = DesiHesapla(en, boy, yukseklik);
        string sinif = PaketSinifiBelirle(desi, out decimal tabanUcreti);
        decimal ekUcret = MesafeEkUcreti(bolge);
        decimal toplam = tabanUcreti + ekUcret;

        // Hata ayıklama için bu satıra kesme noktası konulabilir.
        takipNolari[i] = "KR" + (1001 + i);
        gondericiler[i] = gonderici;
        alicilar[i] = alici;
        enler[i] = en;
        boylar[i] = boy;
        yukseklikler[i] = yukseklik;
        desiler[i] = desi;
        paketSiniflari[i] = sinif;
        bolgeSayilari[i] = bolge;
        toplamUcretler[i] = toplam;
        kayitSayisi++;
    }

    static partial void OrnekleriYukle()
    {
        // Örnekler de yeni kayıtlarla aynı işlemlerden geçer.
        Kaydet("Ayşe Yılmaz", "Deniz Kaya", 40, 30, 25, 3);
        Kaydet("Murat Aydın", "Ece Yıldız", 30, 20, 10, 1);
        Kaydet("Selin Aksoy", "Mert Demir", 60, 40, 25, 6);
        Kaydet("Can Arslan", "İpek Şahin", 30, 25, 20, 2);
        Kaydet("Zeynep Koç", "Deniz Acar", 50, 30, 30, 5);
    }

    static partial void YeniKargoEkle()
    {
        string gonderici = MetinOku("Gönderici adı soyadı: ");
        string alici = MetinOku("Alıcı adı soyadı: ");
        OlculeriOku(out double en, out double boy, out double yukseklik);
        int bolge = BolgeOku();
        Kaydet(gonderici, alici, en, boy, yukseklik, bolge);

        Console.WriteLine("\nKargo kaydedildi.");
        TabloBasligi();
        SatirYaz(kayitSayisi - 1);
    }

    const string SatirBicimi = "{0,-8} {1,-15} {2,-15} {3,-17} {4,8} {5,-6} {6,5} {7,11}";

    static void TabloBasligi()
    {
        Console.WriteLine(SatirBicimi, "Takip no", "Gönderici", "Alıcı",
            "En×Boy×Yüks. (cm)", "Desi", "Sınıf", "Bölge", "Toplam (TL)");
        Console.WriteLine(new string('-', 92));
    }

    static void SatirYaz(int i)
    {
        string olculer = $"{enler[i]} x {boylar[i]} x {yukseklikler[i]}";
        Console.WriteLine(SatirBicimi, takipNolari[i], gondericiler[i], alicilar[i],
            olculer, $"{desiler[i]:F2}", paketSiniflari[i], bolgeSayilari[i],
            toplamUcretler[i].ToString("F2"));
    }
}
