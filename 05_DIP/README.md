# DIP – Dependency Inversion Principle (zasada odwrócenia zależności)

## Definicja

1. Moduły wysokiego poziomu nie powinny zależeć od modułów niskiego poziomu. Oba powinny zależeć od abstrakcji.
2. Abstrakcje nie powinny zależeć od szczegółów. Szczegóły powinny zależeć od abstrakcji.

## Problem

Logika analizy pomiarów (`Analiza`) bezpośrednio tworzy konkretną klasę `ZapisDoPliku`. Zmiana sposobu zapisu wymaga edycji logiki analizy.

## Wariant Before

Plik: `Before/Program.cs`

- Klasa `Analiza` w metodzie `Wykonaj` tworzy `new ZapisDoPliku()`.
- Logika analizy zna mechanizm zapisu.
- Program wypisuje wynik `Średnia: 5, Mediana: 5, Rozstęp: 6` i informację, że zmiana zapisu wymaga edycji `Analiza`.

## Wariant After

Plik: `After/Program.cs`

- Interfejs `IZapisRaportu` z metodą `Zapisz(string raport)`.
- Trzy implementacje: `ZapisDoPliku`, `ZapisDoKonsoli`, `ZapisWPamieci`.
- `Analiza` otrzymuje `IZapisRaportu` przez konstruktor i nie zna konkretnej klasy.
- `Program.cs` wybiera implementację i uruchamia tę samą `Analiza` trzy razy.
- `ZapisWPamieci` pozwala sprawdzić raport bez systemu plików: program porównuje go z oczekiwanym tekstem i wypisuje `Weryfikacja raportu: OK`.

## Najważniejsze różnice w kodzie

| Aspekt | Before | After |
|---|---|---|
| Zależność `Analiza` | Od konkretnej klasy `ZapisDoPliku` | Od interfejsu `IZapisRaportu` |
| Tworzenie zależności | Wewnątrz `Analiza` (`new ZapisDoPliku()`) | Przez konstruktor, z zewnątrz |
| Zmiana sposobu zapisu | Edycja `Analiza` | Nowa klasa implementująca `IZapisRaportu` |
| Testowanie raportu | Wymaga pliku | Możliwe w pamięci (`ZapisWPamieci`) |

## DIP a Dependency Injection

- **DIP** (Dependency Inversion Principle) to **zasada projektowa**: kierunek zależności idzie w stronę abstrakcji. Mówi, *od czego* powinna zależeć klasa.
- **DI** (Dependency Injection) to **technika**: sposób dostarczenia zależności z zewnątrz, na przykład przez konstruktor. Mówi, *jak* zależność trafia do klasy.
- Kontener DI to narzędzie, które automatyzuje wstrzykiwanie. W tym projekcie go nie używamy: `Program.cs` tworzy obiekty ręcznie.

Wariant After stosuje zarówno DIP (zależność od `IZapisRaportu`), jak i DI (przekazanie implementacji przez konstruktor). Można jednak zastosować DIP bez kontenera, a DI bez zasady, która mówi, od czego zależeć.

## Korzyści z refaktoryzacji

- `Analiza` nie zmienia się przy dodawaniu nowych sposobów zapisu.
- Logikę analizy można sprawdzić bez systemu plików.
- Łatwo zamienić implementację zapisu, na przykład podczas testów.

## Zadanie dla studenta

Dodaj klasę `ZapisWielkimiLiterami`, która implementuje `IZapisRaportu` i wypisuje raport w wielkich literach (`ToUpperInvariant`). Podłącz ją w `After/Program.cs` do `Analiza` bez zmieniania samej klasy `Analiza`.

## Pytanie kontrolne

Czym różni się DIP od DI? Czy można zastosować DIP bez kontenera DI? Podaj przykład z tego projektu.
