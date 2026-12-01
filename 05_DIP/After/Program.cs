using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== DIP (Dependency Inversion Principle) | wariant AFTER ===");
Console.WriteLine("Opis: Analiza zależy od abstrakcji IZapisRaportu, a konkretną implementację dostaje z zewnątrz.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");
Console.WriteLine();

var dane = new double[] { 2, 4, 6, 8 };
var sciezkaRaportu = Path.Combine(AppContext.BaseDirectory, "raport.txt");

// Ta sama klasa Analiza z trzema różnymi implementacjami zapisu.
Console.WriteLine("--- 1. ZapisDoPliku ---");
new Analiza(new ZapisDoPliku(sciezkaRaportu)).Wykonaj(dane);
Console.WriteLine($"Plik: {sciezkaRaportu}");
Console.WriteLine();

Console.WriteLine("--- 2. ZapisDoKonsoli ---");
new Analiza(new ZapisDoKonsoli()).Wykonaj(dane);
Console.WriteLine();

Console.WriteLine("--- 3. ZapisWPamieci (bez systemu plików) ---");
var pamiec = new ZapisWPamieci();
new Analiza(pamiec).Wykonaj(dane);
Console.WriteLine($"Raport w pamięci: {pamiec.Raport}");

// Weryfikacja poprawności raportu bez dotykania dysku.
var oczekiwany = "Średnia: 5, Mediana: 5, Rozstęp: 6";
Console.WriteLine(pamiec.Raport == oczekiwany ? "Weryfikacja raportu: OK" : "Weryfikacja raportu: BŁĄD");
Console.WriteLine();

Console.WriteLine("DIP: Analiza zależy od interfejsu IZapisRaportu, a nie od ZapisDoPliku.");
Console.WriteLine("DI (Dependency Injection): sposób dostarczenia zależności - tu przez konstruktor,");
Console.WriteLine("a wybór implementacji robi ręcznie Program.cs (bez kontenera DI).");
Console.WriteLine("Konsekwencja: nowy sposób zapisu = nowa klasa IZapisRaportu, Analiza się nie zmienia.");

// Abstrakcja: wysokopoziomowa logika zależy od tego interfejsu.
interface IZapisRaportu
{
    void Zapisz(string raport);
}

// Logika analizy: nie wie, gdzie trafi raport.
class Analiza
{
    private readonly IZapisRaportu zapis;

    private static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

    public Analiza(IZapisRaportu zapis)
    {
        this.zapis = zapis;
    }

    public string Wykonaj(double[] dane)
    {
        var posortowane = dane.OrderBy(x => x).ToArray();
        var mediana = (posortowane[(posortowane.Length - 1) / 2] + posortowane[posortowane.Length / 2]) / 2.0;
        var raport = $"Średnia: {Fmt(dane.Average())}, Mediana: {Fmt(mediana)}, Rozstęp: {Fmt(dane.Max() - dane.Min())}";

        zapis.Zapisz(raport);
        return raport;
    }
}

class ZapisDoPliku : IZapisRaportu
{
    private readonly string sciezka;

    public ZapisDoPliku(string sciezka)
    {
        this.sciezka = sciezka;
    }

    public void Zapisz(string raport) => File.WriteAllText(sciezka, raport + Environment.NewLine);
}

class ZapisDoKonsoli : IZapisRaportu
{
    public void Zapisz(string raport) => Console.WriteLine($"Raport: {raport}");
}

// Implementacja do testów: trzyma raport w pamięci.
class ZapisWPamieci : IZapisRaportu
{
    public string Raport { get; private set; } = "";

    public void Zapisz(string raport) => Raport = raport;
}
