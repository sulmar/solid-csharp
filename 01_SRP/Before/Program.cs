using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== SRP (Single Responsibility Principle) | wariant BEFORE ===");
Console.WriteLine("Opis: jedna klasa czyta dane, liczy wynik i zapisuje raport.");
Console.WriteLine("Dane wejściowe: pomiary.txt -> 2, 4, 6, 8");

var analiza = new AnalizaPomiarow();
var raport = analiza.Uruchom(
    Path.Combine(AppContext.BaseDirectory, "pomiary.txt"),
    Path.Combine(AppContext.BaseDirectory, "raport.txt"));

Console.WriteLine($"Wynik: {raport}");
Console.WriteLine("Konsekwencja: zmiana formatu wejścia, algorytmu albo sposobu zapisu");
Console.WriteLine("wymaga edycji TEJ SAMEJ klasy AnalizaPomiarow (naruszenie SRP).");

// Jedna klasa z trzema odpowiedzialnościami.
class AnalizaPomiarow
{
    public string Uruchom(string sciezkaPomiarow, string sciezkaRaportu)
    {
        // Odpowiedzialność 1: odczyt danych (format: jedna liczba w wierszu).
        // Zmiana formatu (np. liczby oddzielone średnikiem) wymaga zmiany TEJ klasy.
        var pomiary = File.ReadAllLines(sciezkaPomiarow)
            .Where(linia => !string.IsNullOrWhiteSpace(linia))
            .Select(linia => double.Parse(linia, CultureInfo.InvariantCulture))
            .ToArray();

        // Odpowiedzialność 2: obliczenia (algorytm: średnia).
        // Zmiana algorytmu również wymaga zmiany TEJ klasy.
        var srednia = pomiary.Average();
        var raport = $"Średnia: {srednia.ToString(CultureInfo.InvariantCulture)}";

        // Odpowiedzialność 3: zapis raportu do pliku.
        // Zmiana sposobu zapisu (np. JSON, baza danych) również wymaga zmiany TEJ klasy.
        File.WriteAllText(sciezkaRaportu, raport + Environment.NewLine);
        return raport;
    }
}
