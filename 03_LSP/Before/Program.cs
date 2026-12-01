using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== LSP (Liskov Substitution Principle) | wariant BEFORE ===");
Console.WriteLine("Opis: NormalizacjaWMiejscu modyfikuje dane wejściowe, łamiąc kontrakt INormalizacja.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");
Console.WriteLine();

// 1. Poprawna implementacja.
var daneA = new double[] { 2, 4, 6, 8 };
Console.WriteLine($"Dane przed normalizacją: {Formatuj(daneA)}");
INormalizacja poprawna = new NormalizacjaMaxAbs();
Console.WriteLine($"Wynik (MaxAbs): {Formatuj(poprawna.Normalizuj(daneA))}");
Console.WriteLine($"Oryginalne dane po normalizacji: {Formatuj(daneA)}");
SprawdzKontrakt(poprawna);
Console.WriteLine();

// 2. Implementacja naruszająca kontrakt.
var daneB = new double[] { 2, 4, 6, 8 };
Console.WriteLine($"Dane przed normalizacją: {Formatuj(daneB)}");
INormalizacja wMiejscu = new NormalizacjaWMiejscu();
Console.WriteLine($"Wynik (WMiejscu): {Formatuj(wMiejscu.Normalizuj(daneB))}");
Console.WriteLine($"Oryginalne dane po normalizacji: {Formatuj(daneB)}");
try
{
    SprawdzKontrakt(wMiejscu);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Wykryto naruszenie kontraktu w {wMiejscu.GetType().Name}: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("Konsekwencja: klient ufa interfejsowi INormalizacja, a NormalizacjaWMiejscu psuje dane źródłowe.");
Console.WriteLine("Podstawienie jej w miejsce INormalizacja zmienia zachowanie programu (naruszenie LSP).");

static string Formatuj(double[] tablica) =>
    string.Join(", ", tablica.Select(x => x.ToString("0.###", CultureInfo.InvariantCulture)));

// Sprawdza kontrakt INormalizacja. Rzuca wyjątek przy naruszeniu.
static void SprawdzKontrakt(INormalizacja normalizacja)
{
    var wejscie = new double[] { 2, 4, 6, 8 };
    var kopiaWejscia = (double[])wejscie.Clone();
    var wynik = normalizacja.Normalizuj(wejscie);

    if (!wejscie.SequenceEqual(kopiaWejscia))
        throw new InvalidOperationException("dane wejściowe zostały zmodyfikowane.");
    if (ReferenceEquals(wynik, wejscie))
        throw new InvalidOperationException("zwrócono tę samą tablicę zamiast nowej.");
    if (wynik.Length != wejscie.Length)
        throw new InvalidOperationException("wynik ma inną długość niż wejście.");

    var zera = new double[] { 0, 0, 0 };
    var wynikZer = normalizacja.Normalizuj(zera);
    if (wynikZer.Any(x => double.IsNaN(x)))
        throw new InvalidOperationException("dla tablicy zerowej wynik zawiera NaN.");

    Console.WriteLine($"Kontrakt OK: {normalizacja.GetType().Name}");
}

// Kontrakt: przyjmuje niepustą tablicę liczb, zwraca NOWĄ tablicę tej samej długości,
// nie modyfikuje danych wejściowych i obsługuje tablicę samych zer.
interface INormalizacja
{
    double[] Normalizuj(double[] dane);
}

// Poprawna implementacja: dzieli przez maksimum modułów, zwraca nową tablicę.
class NormalizacjaMaxAbs : INormalizacja
{
    public double[] Normalizuj(double[] dane)
    {
        var maxAbs = dane.Max(x => Math.Abs(x));
        if (maxAbs == 0)
            return new double[dane.Length];
        return dane.Select(x => x / maxAbs).ToArray();
    }
}

// Niepoprawna implementacja: zapisuje wynik w oryginalnej tablicy i zwraca ją.
class NormalizacjaWMiejscu : INormalizacja
{
    public double[] Normalizuj(double[] dane)
    {
        var max = dane.Max();
        for (var i = 0; i < dane.Length; i++)
        {
            dane[i] = dane[i] / max; // modyfikacja danych wejściowych!
        }
        return dane; // zwrot tej samej tablicy
    }
}
