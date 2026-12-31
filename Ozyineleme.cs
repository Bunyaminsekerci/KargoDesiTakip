internal static partial class Program
{
    static decimal MesafeEkUcreti(int n)
    {
        // Durma koşulu: Aktarma kalmayınca eklenecek tutar sıfırdır.
        if (n <= 0)
            return 0m;

        // Her çağrıda en üstteki kademeyi hesapla, kalanını aynı metoda bırak.
        // Böylece çok büyük n değerlerinde bile çağrı sayısı sınırlı kalır.
        if (n > 5)
            return (n - 5) * SonKademe + MesafeEkUcreti(5);
        if (n > 2)
            return (n - 2) * IkinciKademe + MesafeEkUcreti(2);
        return IlkKademe + MesafeEkUcreti(n - 1);
    }

    static partial void MesafeOnizle()
    {
        int bolge = BolgeOku();
        Console.WriteLine($"Mesafe ek ücreti: {MesafeEkUcreti(bolge):F2} TL");
    }
}
