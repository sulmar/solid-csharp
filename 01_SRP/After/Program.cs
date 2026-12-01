using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== SRP (Single Responsibility Principle) | wariant AFTER ===");
Console.WriteLine("Opis: każda klasa ma jedną odpowiedzialność, Program.cs tylko koordynuje ich pracę.");
Console.WriteLine("Dane wejściowe: pomiary.txt -> 2, 4, 6, 8");

var kalkulator = new KalkulatorStatystyk();

// Demonstracja: średnią można policzyć bez systemu plików.
var sredniaZTablicy = kalkulator.Srednia(new double[] { 2, 4, 6, 8 });
Console.WriteLine($"Średnia z tablicy w pamięci (bez pliku): {Fmt(sredniaZTablicy)}");

// Koordynacja: Program.cs łączy klasy, ale sam nie czyta, nie liczy i nie zapisuje.
var sciezkaPomiarow = Path.Combine(AppContext.BaseDirectory, "pomiary.txt");
var sciezkaRaportu = Path.Combine(AppContext.BaseDirectory, "raport.txt");

var pomiary = new CzytnikPomiarow().Wczytaj(sciezkaPomiarow);
var srednia = kalkulator.Srednia(pomiary);
var raport = $"Średnia: {Fmt(srednia)}";

new ZapisDoPliku().Zapisz(sciezkaRaportu, raport);

Console.WriteLine($"Wynik: {raport}");
Console.WriteLine($"Zapisano raport do pliku: {sciezkaRaportu}");
Console.WriteLine("Konsekwencja: zmiana formatu wejścia dotyczy tylko CzytnikPomiarow,");
Console.WriteLine("algorytmu - tylko KalkulatorStatystyk, a zapisu - tylko ZapisDoPliku.");

static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

// Odpowiedzialność: odczyt pomiarów z pliku.
class CzytnikPomiarow
{
    public double[] Wczytaj(string sciezka) => File.ReadAllLines(sciezka)
        .Where(linia => !string.IsNullOrWhiteSpace(linia))
        .Select(linia => double.Parse(linia, CultureInfo.InvariantCulture))
        .ToArray();
}

// Odpowiedzialność: obliczenia statystyczne (nie zna plików).
class KalkulatorStatystyk
{
    public double Srednia(double[] dane) => dane.Average();
}

// Odpowiedzialność: zapis tekstu do pliku.
class ZapisDoPliku
{
    public void Zapisz(string sciezka, string tresc) =>
        File.WriteAllText(sciezka, tresc + Environment.NewLine);
}
