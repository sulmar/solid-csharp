using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== OCP (Open/Closed Principle) | wariant BEFORE ===");
Console.WriteLine("Opis: KalkulatorStatystyk wybiera algorytm instrukcją switch.");
Console.WriteLine("Dodanie nowego algorytmu wymaga modyfikacji istniejącej metody Oblicz.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");

var dane = new double[] { 2, 4, 6, 8 };
var kalkulator = new KalkulatorStatystyk();

foreach (var algorytm in new[] { "srednia", "rozstep" })
{
    Console.WriteLine($"Wynik ({algorytm}): {Fmt(kalkulator.Oblicz(algorytm, dane))}");
}

// Próba użycia algorytmu, którego klasa jeszcze nie obsługuje.
try
{
    Console.WriteLine($"Wynik (mediana): {Fmt(kalkulator.Oblicz("mediana", dane))}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Błąd: {ex.Message}");
}

Console.WriteLine("Konsekwencja: aby dodać medianę, trzeba zmodyfikować metodę Oblicz (dopisać case).");
Console.WriteLine("Sam switch nie jest błędem - problemem jest to, że nowy przypadek wymaga edycji istniejącego kodu.");

static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

class KalkulatorStatystyk
{
    public double Oblicz(string algorytm, double[] dane)
    {
        switch (algorytm)
        {
            case "srednia":
                return dane.Average();
            case "rozstep":
                return dane.Max() - dane.Min();
            default:
                throw new ArgumentException($"Nieznany algorytm: {algorytm}");
        }
    }
}
