using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== DIP (Dependency Inversion Principle) | wariant BEFORE ===");
Console.WriteLine("Opis: klasa Analiza sama tworzy konkretną klasę ZapisDoPliku.");
Console.WriteLine("Dane wejściowe: 2, 4, 6, 8");

var raport = new Analiza().Wykonaj(new double[] { 2, 4, 6, 8 });

Console.WriteLine($"Wynik: {raport}");
Console.WriteLine($"Zapisano do pliku: {Path.Combine(AppContext.BaseDirectory, "raport.txt")}");
Console.WriteLine("Konsekwencja: zmiana sposobu zapisu (konsola, pamięć, inny format) wymaga edycji klasy Analiza.");

// Wysokopoziomowa logika zależy od niskopoziomowego szczegółu.
class Analiza
{
    private static string Fmt(double wartosc) => wartosc.ToString("0.###", CultureInfo.InvariantCulture);

    public string Wykonaj(double[] dane)
    {
        var posortowane = dane.OrderBy(x => x).ToArray();
        var mediana = (posortowane[(posortowane.Length - 1) / 2] + posortowane[posortowane.Length / 2]) / 2.0;
        var raport = $"Średnia: {Fmt(dane.Average())}, Mediana: {Fmt(mediana)}, Rozstęp: {Fmt(dane.Max() - dane.Min())}";

        // Bezpośrednie tworzenie konkretnej klasy: Analiza zna mechanizm zapisu.
        var zapis = new ZapisDoPliku();
        zapis.Zapisz(raport);
        return raport;
    }
}

class ZapisDoPliku
{
    public void Zapisz(string raport) =>
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "raport.txt"), raport + Environment.NewLine);
}
