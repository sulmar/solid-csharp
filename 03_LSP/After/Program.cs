using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== LSP (Liskov Substitution Principle) | wariant AFTER ===");
Console.WriteLine("Opis: wszystkie implementacje INormalizacja przestrzegają tego samego kontraktu.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");
Console.WriteLine();

INormalizacja[] implementacje =
{
    new NormalizacjaMaxAbs(),
    new NormalizacjaZKopia(),
    new NormalizacjaMinMax(),
};

foreach (var normalizacja in implementacje)
{
    var dane = new double[] { 2, 4, 6, 8 };
    Console.WriteLine($"--- {normalizacja.GetType().Name} ---");
    Console.WriteLine($"Dane przed normalizacją: {Formatuj(dane)}");
    var wynik = normalizacja.Normalizuj(dane);
    Console.WriteLine($"Wynik normalizacji: {Formatuj(wynik)}");
    Console.WriteLine($"Oryginalne dane po normalizacji: {Formatuj(dane)}");
    SprawdzKontrakt(normalizacja);
    Console.WriteLine();
}

Console.WriteLine("Konsekwencja: klient może podstawić dowolną implementację INormalizacja");
Console.WriteLine("bez zaskakujących skutków ubocznych - wszystkie trzy spełniają kontrakt.");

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

    Console.WriteLine("Kontrakt: OK");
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

// Poprawiona wersja dawnej NormalizacjaWMiejscu: pracuje na KOPII, oryginał pozostaje nietknięty.
class NormalizacjaZKopia : INormalizacja
{
    public double[] Normalizuj(double[] dane)
    {
        var wynik = (double[])dane.Clone();
        var max = wynik.Max();
        if (max == 0)
            return wynik; // same zera - kopia zawiera te same zera
        for (var i = 0; i < wynik.Length; i++)
        {
            wynik[i] = wynik[i] / max;
        }
        return wynik;
    }
}

// Drugi poprawny algorytm: skalowanie do przedziału [0, 1].
class NormalizacjaMinMax : INormalizacja
{
    public double[] Normalizuj(double[] dane)
    {
        var min = dane.Min();
        var max = dane.Max();
        if (max == min)
            return new double[dane.Length]; // brak rozstępu - wynik zerowy
        return dane.Select(x => (x - min) / (max - min)).ToArray();
    }
}
