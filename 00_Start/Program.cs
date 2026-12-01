using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Wczytaj pomiary z pliku (jedna liczba w wierszu).
var sciezkaPomiarow = Path.Combine(AppContext.BaseDirectory, "pomiary.txt");
var pomiary = File.ReadAllLines(sciezkaPomiarow)
    .Where(linia => !string.IsNullOrWhiteSpace(linia))
    .Select(linia => double.Parse(linia, CultureInfo.InvariantCulture))
    .ToArray();

// 2. Oblicz średnią.
var srednia = pomiary.Average();

// 3. Wyświetl wynik.
var raport = $"Średnia: {srednia.ToString(CultureInfo.InvariantCulture)}";
Console.WriteLine(raport);

// 4. Zapisz wynik do pliku.
var sciezkaRaportu = Path.Combine(AppContext.BaseDirectory, "raport.txt");
File.WriteAllText(sciezkaRaportu, raport + Environment.NewLine);
Console.WriteLine($"Zapisano raport do pliku: {sciezkaRaportu}");
