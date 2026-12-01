using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ISP (Interface Segregation Principle) | wariant AFTER ===");
Console.WriteLine("Opis: interfejs podzielony na IZapisRaportu i IOdczytRaportu. Klienci biorą tylko to, czego potrzebują.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");

var dane = new double[] { 2, 4, 6, 8 };
var raport = $"Średnia: {Fmt(dane.Average())}, Rozstęp: {Fmt(dane.Max() - dane.Min())}";
Console.WriteLine($"Wynik: {raport}");

// Klient publikujący raport potrzebuje wyłącznie zapisu.
new PublikatorRaportu(new ZapisDoKonsoli()).Publikuj(raport);

// Plik implementuje oba interfejsy, więc może być użyty w obu rolach.
var plik = new ZapisDoPliku(Path.Combine(AppContext.BaseDirectory, "raport.txt"));
new PublikatorRaportu(plik).Publikuj(raport);

IOdczytRaportu odczyt = plik;
Console.WriteLine($"Odczytano z pliku: {odczyt.Odczytaj()}");

// Konsola nie implementuje IOdczytRaportu - poniższy kod nie skompilowałby się:
// IOdczytRaportu konsola = new ZapisDoKonsoli();

Console.WriteLine("Konsekwencja: PublikatorRaportu zależy tylko od IZapisRaportu, więc nie zna metody Odczytaj.");
Console.WriteLine("ZapisDoKonsoli nie musi udawać odczytu, a zmiany w odczycie nie dotkną publikatora.");

static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

// Wąski interfejs: tylko zapis.
interface IZapisRaportu
{
    void Zapisz(string raport);
}

// Wąski interfejs: tylko odczyt.
interface IOdczytRaportu
{
    string Odczytaj();
}

class ZapisDoPliku : IZapisRaportu, IOdczytRaportu
{
    private readonly string sciezka;

    public ZapisDoPliku(string sciezka)
    {
        this.sciezka = sciezka;
    }

    public void Zapisz(string raport) => File.WriteAllText(sciezka, raport);

    public string Odczytaj() => File.ReadAllText(sciezka);
}

class ZapisDoKonsoli : IZapisRaportu
{
    public void Zapisz(string raport) => Console.WriteLine($"Raport: {raport}");
}

// Klient publikujący raport: zależy wyłącznie od możliwości zapisu.
class PublikatorRaportu
{
    private readonly IZapisRaportu zapis;

    public PublikatorRaportu(IZapisRaportu zapis)
    {
        this.zapis = zapis;
    }

    public void Publikuj(string tresc) => zapis.Zapisz(tresc);
}
