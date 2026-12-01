# OCP – Open/Closed Principle (zasada otwarte-zamknięte)

## Definicja

Moduły powinny być otwarte na rozszerzanie, ale zamknięte na modyfikację. Nowe zachowanie dodajemy przez nowy kod, a nie przez edycję działającego kodu.

Ważne: sama instrukcja `switch` nie narusza OCP. Problemem jest to, że każdy nowy przypadek wymaga edycji istniejącej metody.

## Problem

Klasa `KalkulatorStatystyk` wybiera algorytm w metodzie `Oblicz`. Dodanie nowego algorytmu (na przykład mediany) wymaga zmiany tej metody.

## Wariant Before

Plik: `Before/Program.cs`

- `KalkulatorStatystyk.Oblicz(string algorytm, double[] dane)` używa `switch` z przypadkami `srednia` i `rozstep`.
- Program próbuje obliczyć medianę, która nie jest obsługiwana. Metoda rzuca `ArgumentException`, a program wypisuje `Błąd: Nieznany algorytm: mediana`.
- Konsekwencja: aby dodać medianę, trzeba dopisać `case` do istniejącej metody.

## Wariant After

Plik: `After/Program.cs`

- Interfejs `IStatystyka` z właściwością `Nazwa` i metodą `Oblicz(double[] dane)`.
- Osobne klasy: `Srednia`, `Rozstep`, `Mediana`.
- `KalkulatorStatystyk.Oblicz(IEnumerable<IStatystyka>, double[])` nie zna konkretnych algorytmów. Działa na kolekcji interfejsów i zwraca wyniki w słowniku.
- Program.cs tworzy listę algorytmów. Dodanie nowego algorytmu to nowa klasa i jedna linia w tej liście.

## Najważniejsze różnice w kodzie

| Aspekt | Before | After |
|---|---|---|
| Wybór algorytmu | `switch` po nazwie tekstowej | Polimorfizm: kolekcja obiektów `IStatystyka` |
| Dodanie mediany | Edycja metody `Oblicz` | Nowa klasa `Mediana` i wpis do listy |
| Istniejące klasy | Trzeba je zmienić | Nie są zmieniane |
| Nieobsługiwany algorytm | Wyjątek w trakcie działania | Brak takiej możliwości, bo algorytm jest obiektem |

Uwaga dla studentów: jedyne miejsce, w którym trzeba coś dopisać po dodaniu algorytmu, to lista w `Program.cs`. To punkt składania aplikacji, a nie kod algorytmu. Dzięki temu algorytmy i kalkulator pozostają zamknięte na zmiany.

## Korzyści z refaktoryzacji

- Nowe algorytmy nie ryzykują uszkodzenia działających.
- Każdy algorytm można testować osobno.
- Kod wykonujący obliczenia jest stabilny, a rozszerzanie polega na dodawaniu klas.

## Zadanie dla studenta

Dodaj klasę `Maksimum`, która implementuje `IStatystyka` i zwraca największą wartość w tablicy. Zarejestruj ją w liście algorytmów w `After/Program.cs` i sprawdź wynik. Nie zmieniaj klas `Srednia`, `Rozstep`, `Mediana` ani `KalkulatorStatystyk`.

## Pytanie kontrolne

Co musisz zmienić w wariancie After, aby dodać nowy algorytm statystyczny? Czy w wariancie Before wystarczyłoby to samo? Dlaczego?
