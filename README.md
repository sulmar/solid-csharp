# SOLID.Demo – zasady SOLID na przykładzie analizy pomiarów

Projekt dydaktyczny w C# (.NET 10), który pokazuje wszystkie pięć zasad SOLID na jednym, prostym zadaniu: analizie zestawu pomiarów (dane: `2, 4, 6, 8`).

Każda zasada ma dwa warianty:

- **Before** – kod naruszający zasadę, z widocznymi problemami projektowymi.
- **After** – kod po refaktoryzacji, zgodny z zasadą.

Oba warianty realizują tę samą funkcjonalność, więc różnice dotyczą struktury, zależności i możliwości rozszerzania.

Wersja tego projektu w Python [solid-csharp](https://github.com/sulmar/solid-python). Każdy program robi dokładnie to samo co odpowiednik w C#, a kod i komentarze są przepisane tak, żeby oba repozytoria można było omawiać równolegle.


## Wprowadzenie do SOLID

SOLID to zbiór pięciu zasad projektowania obiektowego, które mają ułatwiać utrzymanie i rozwijanie oprogramowania:

| Litera | Zasada | Opis |
|---|---|---|
| **S** | Single Responsibility Principle (SRP) | Klasa ma jedną odpowiedzialność, czyli jeden powód do zmiany. |
| **O** | Open/Closed Principle (OCP) | Kod powinien być otwarty na rozszerzanie, a zamknięty na modyfikację istniejących części. |
| **L** | Liskov Substitution Principle (LSP) | Implementacja może zastąpić inną, jeśli przestrzega tego samego kontraktu. |
| **I** | Interface Segregation Principle (ISP) | Klienci nie powinni zależeć od metod, których nie używają. |
| **D** | Dependency Inversion Principle (DIP) | Moduły wysokiego poziomu zależą od abstrakcji, a nie od konkretnych klas. |

## Struktura rozwiązania

```
SOLID.Demo/
├── SOLID.Demo.sln          rozwiązanie z 11 projektami
├── README.md               ten plik
├── 00_Start/               punkt wyjścia: Program.cs, pomiary.txt, csproj
├── 01_SRP/
│   ├── README.md
│   ├── Before/             projekt konsolowy (naruszenie)
│   └── After/              projekt konsolowy (po refaktoryzacji)
├── 02_OCP/                 jak wyżej
├── 03_LSP/                 jak wyżej
├── 04_ISP/                 jak wyżej
└── 05_DIP/                 jak wyżej
```

Każdy projekt (`Before` i `After`) to osobna aplikacja konsolowa z własnym `Program.cs` i plikiem `.csproj`. Projekty nie korzystają ze wspólnych bibliotek i działają niezależnie od siebie.

Plik `pomiary.txt` znajduje się w `00_Start`. Projekty SRP kopiują go do katalogu wyjściowego przez wpis w `.csproj`, więc każdy z nich można uruchomić samodzielnie.

## Wymagania i kompilacja

Wymagany jest **.NET 10 SDK**. Sprawdzenie wersji:

```bash
dotnet --list-sdks
```

Kompilacja całego rozwiązania (z katalogu głównego):

```bash
dotnet build SOLID.Demo.sln
```

## Uruchamianie przykładów

Każdy przykład można uruchomić osobno:

```bash
dotnet run --project 00_Start

dotnet run --project 01_SRP/Before
dotnet run --project 01_SRP/After

dotnet run --project 02_OCP/Before
dotnet run --project 02_OCP/After

dotnet run --project 03_LSP/Before
dotnet run --project 03_LSP/After

dotnet run --project 04_ISP/Before
dotnet run --project 04_ISP/After

dotnet run --project 05_DIP/Before
dotnet run --project 05_DIP/After
```

Programy, które zapisują raport do pliku (`00_Start`, SRP, ISP, DIP), tworzą `raport.txt` w katalogu `bin/Debug/net10.0/` danego projektu. Pozostałe przykłady (OCP, LSP) nie zapisują plików.

Każdy program wypisuje nazwę zasady, wariant (Before/After), opis, dane wejściowe, wynik oraz informację o konsekwencji decyzji projektowej.

## Oczekiwane wyniki

Dla danych `2, 4, 6, 8`:

| Wielkość | Wynik |
|---|---|
| Średnia | 5 |
| Mediana | 5 |
| Rozstęp | 6 |
| Normalizacja względem maksimum | 0.25, 0.5, 0.75, 1 |

## Podsumowanie zasad

| Zasada | Problem pokazany w Before | Kluczowa zmiana w After | Projekty |
|---|---|---|---|
| **SRP** | Jedna klasa `AnalizaPomiarow` czyta dane, liczy i zapisuje raport | Trzy klasy: `CzytnikPomiarow`, `KalkulatorStatystyk`, `ZapisDoPliku`; `Program.cs` koordynuje | `01_SRP/Before`, `01_SRP/After` |
| **OCP** | `switch` w `KalkulatorStatystyk.Oblicz`; nowy algorytm wymaga edycji metody | Interfejs `IStatystyka` i osobne klasy: `Srednia`, `Rozstep`, `Mediana` | `02_OCP/Before`, `02_OCP/After` |
| **LSP** | `NormalizacjaWMiejscu` modyfikuje dane wejściowe, łamiąc kontrakt | Implementacje zgodne z kontraktem (`NormalizacjaZKopia`, `NormalizacjaMinMax`) i sprawdzenie kontraktu | `03_LSP/Before`, `03_LSP/After` |
| **ISP** | Gruby interfejs `IRaport` (Zapisz + Odczytaj); `ZapisDoKonsoli` rzuca wyjątek | Interfejsy `IZapisRaportu` i `IOdczytRaportu`; klient publikujący zależy tylko od zapisu | `04_ISP/Before`, `04_ISP/After` |
| **DIP** | `Analiza` sama tworzy `ZapisDoPliku` | `Analiza` dostaje `IZapisRaportu` przez konstruktor; wybór implementacji w `Program.cs` | `05_DIP/Before`, `05_DIP/After` |

## Proponowana kolejność omawiania

1. **00_Start** – punkt odniesienia: prosty program, bez interfejsów i dodatkowych klas. Pokazuje wczytywanie, obliczenia, wyświetlanie i zapis.
2. **SRP** – Before, potem After. Pytanie prowadzące: co zmieni się, gdy dane będą oddzielone średnikiem?
3. **OCP** – Before (dodanie mediany wymaga edycji), potem After (dodanie mediany to nowa klasa).
4. **LSP** – Before (naruszenie kontraktu wykryte przez `SprawdzKontrakt`), potem After (wszystkie implementacje przechodzą sprawdzenie).
5. **ISP** – Before (`ZapisDoKonsoli` udaje odczyt), potem After (interfejsy rozdzielone).
6. **DIP** – Before (`Analiza` zależy od `ZapisDoPliku`), potem After (wstrzykiwanie przez konstruktor, trzy implementacje zapisu, weryfikacja w pamięci).

Dobrze jest otworzyć `Before/Program.cs` i `After/Program.cs` obok siebie i porównać je w tej samej kolejności.

## Dokumentacja poszczególnych zasad

- [01_SRP/README.md](01_SRP/README.md)
- [02_OCP/README.md](02_OCP/README.md)
- [03_LSP/README.md](03_LSP/README.md)
- [04_ISP/README.md](04_ISP/README.md)
- [05_DIP/README.md](05_DIP/README.md)
