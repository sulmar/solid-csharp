using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ISP (Interface Segregation Principle) | wariant BEFORE ===");
Console.WriteLine("Opis: interfejs IRaport zawiera Zapisz i Odczytaj, więc ZapisDoKonsoli musi mieć obie metody.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");

var dane = new double[] { 2, 4, 6, 8 };
var raport = $"Średnia: {Fmt(dane.Average())}, Rozstęp: {Fmt(dane.Max() - dane.Min())}";
Console.WriteLine($"Wynik: {raport}");

// Klient publikujący raport: potrzebuje tylko zapisu.
var konsola = new ZapisDoKonsoli();
new PublikatorRaportu(konsola).Publikuj(raport);

// Konsola nie potrafi odczytać raportu - metoda Odczytaj rzuca wyjątek.
try
{
    Console.WriteLine(konsola.Odczytaj());
}
catch (NotSupportedException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}");
}

var plik = new ZapisDoPliku(Path.Combine(AppContext.BaseDirectory, "raport.txt"));
new PublikatorRaportu(plik).Publikuj(raport);
Console.WriteLine($"Odczytano z pliku: {plik.Odczytaj()}");

Console.WriteLine("Konsekwencja: PublikatorRaportu widzi pełny IRaport, więc zależy od Odczytaj,");
Console.WriteLine("choć jej nigdy nie wywołuje. Klasa ZapisDoKonsoli musi udawać możliwość odczytu.");

static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

// Za gruby interfejs: zapis i odczyt w jednym kontrakcie.
interface IRaport
{
    void Zapisz(string raport);
    string Odczytaj();
}

class ZapisDoPliku : IRaport
{
    private readonly string sciezka;

    public ZapisDoPliku(string sciezka)
    {
        this.sciezka = sciezka;
    }

    public void Zapisz(string raport) => File.WriteAllText(sciezka, raport);

    public string Odczytaj() => File.ReadAllText(sciezka);
}

class ZapisDoKonsoli : IRaport
{
    public void Zapisz(string raport) => Console.WriteLine($"Raport: {raport}");

    // Wymuszona metoda, której konsola nie obsługuje.
    public string Odczytaj() =>
        throw new NotSupportedException("Konsola nie obsługuje odczytu raportu.");
}

// Klient, który tylko publikuje raport, ale zależy od pełnego IRaport.
class PublikatorRaportu
{
    private readonly IRaport raport;

    public PublikatorRaportu(IRaport raport)
    {
        this.raport = raport;
    }

    public void Publikuj(string tresc) => raport.Zapisz(tresc);
}
