internal static partial class Program
{
    static partial void SiraliListele()
    {
        // Yalnızca dolu indisleri ve ücretlerin kopyasını sırala.
        // Asıl diziler değişmediği için kargo bilgileri birbirine karışmaz.
        int[] indisler = new int[kayitSayisi];
        decimal[] ucretKopyasi = new decimal[kayitSayisi];
        for (int i = 0; i < kayitSayisi; i++)
        {
            indisler[i] = i;
            ucretKopyasi[i] = toplamUcretler[i];
        }
        Array.Sort(ucretKopyasi, indisler);

        Console.WriteLine($"\nÜcrete göre artan liste ({kayitSayisi} kayıt)");
        TabloBasligi();
        foreach (int i in indisler)
            SatirYaz(i);
    }

    static partial void KargoAra()
    {
        // Türkçe küçük harf dönüşümü, İpek ve ipek sorgularını eşleştirir.
        string aranan = MetinOku("Takip no veya alıcı adı: ").ToLower();
        int bulunan = 0;
        for (int i = 0; i < kayitSayisi; i++)
        {
            if (takipNolari[i].ToLower().Contains(aranan) ||
                alicilar[i].ToLower().Contains(aranan))
            {
                if (bulunan == 0)
                    TabloBasligi();
                SatirYaz(i);
                bulunan++;
            }
        }

        if (bulunan == 0)
            Console.WriteLine("Eşleşen kargo bulunamadı.");
        else
            Console.WriteLine($"Eşleşen kayıt sayısı: {bulunan}");
    }
}
