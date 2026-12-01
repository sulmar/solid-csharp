using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== OCP (Open/Closed Principle) | wariant AFTER ===");
Console.WriteLine("Opis: każdy algorytm to osobna klasa IStatystyka. Kalkulator działa na kolekcji interfejsów.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");

var dane = new double[] { 2, 4, 6, 8 };

// Rejestracja algorytmów. Dodanie nowego algorytmu = nowa klasa + jedna linia tutaj.
var algorytmy = new List<IStatystyka>
{
    new Srednia(),
    new Rozstep(),
    new Mediana(),
};

var wyniki = new KalkulatorStatystyk().Oblicz(algorytmy, dane);
foreach (var (nazwa, wartosc) in wyniki)
{
    Console.WriteLine($"Wynik ({nazwa}): {Fmt(wartosc)}");
}

Console.WriteLine("Konsekwencja: mediana wymagała nowej klasy Mediana i wpisu do kolekcji.");
Console.WriteLine("Klasy Srednia, Rozstep ani KalkulatorStatystyk nie zostały zmienione.");

static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

// Kontrakt algorytmu statystycznego.
interface IStatystyka
{
    string Nazwa { get; }
    double Oblicz(double[] dane);
}

class Srednia : IStatystyka
{
    public string Nazwa => "srednia";

    public double Oblicz(double[] dane) => dane.Average();
}

class Rozstep : IStatystyka
{
    public string Nazwa => "rozstep";

    public double Oblicz(double[] dane) => dane.Max() - dane.Min();
}

// Nowy algorytm dodany bez zmiany powyższych klas.
class Mediana : IStatystyka
{
    public string Nazwa => "mediana";

    public double Oblicz(double[] dane)
    {
        var posortowane = dane.OrderBy(x => x).ToArray();
        var srodek = posortowane.Length / 2;
        return posortowane.Length % 2 == 1
            ? posortowane[srodek]
            : (posortowane[srodek - 1] + posortowane[srodek]) / 2;
    }
}

// Kod wykonujący obliczenia: nie zna konkretnych algorytmów.
class KalkulatorStatystyk
{
    public Dictionary<string, double> Oblicz(IEnumerable<IStatystyka> algorytmy, double[] dane) =>
        algorytmy.ToDictionary(algorytm => algorytm.Nazwa, algorytm => algorytm.Oblicz(dane));
}
