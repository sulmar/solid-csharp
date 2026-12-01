# SRP – Single Responsibility Principle (zasada jednej odpowiedzialności)

## Definicja

Klasa powinna mieć jeden powód do zmiany, czyli jedną odpowiedzialność. Jeśli klasa czyta dane, liczy wyniki i zapisuje raport, to trzy różne zmiany wymagania (format wejścia, algorytm, format zapisu) dotykają tej samej klasy.

## Problem

Klasa `AnalizaPomiarow` wykonuje wszystkie trzy zadania naraz. Każde z nich ma inny powód do zmiany, a wszystkie są ze sobą sklejone w jednej metodzie.

## Wariant Before

Plik: `Before/Program.cs`

- Klasa `AnalizaPomiarow` z metodą `Uruchom` czyta plik, liczy średnią i zapisuje raport.
- Zmiana formatu wejścia, algorytmu albo sposobu zapisu wymaga edycji tej samej klasy.
- Program wypisuje wynik `Średnia: 5` i informację o konsekwencji.

## Wariant After

Plik: `After/Program.cs`

- `CzytnikPomiarow` – odczytuje liczby z pliku.
- `KalkulatorStatystyk` – liczy średnią. Nie zna plików.
- `ZapisDoPliku` – zapisuje tekst do pliku.
- `Program.cs` tylko łączy te klasy: odczytuje, liczy, zapisuje.
- Demonstracja: średnia z tablicy `2, 4, 6, 8` jest liczona w pamięci, bez pliku (wynik `5`).

## Najważniejsze różnice w kodzie

| Aspekt | Before | After |
|---|---|---|
| Liczba klas | 1 (`AnalizaPomiarow`) | 3 (`CzytnikPomiarow`, `KalkulatorStatystyk`, `ZapisDoPliku`) |
| Obliczenia | Zależą od odczytu i zapisu pliku | Niezależne od systemu plików |
| Rola `Program.cs` | Tylko wywołuje jedną metodę | Koordynuje współpracę klas |

## Korzyści z refaktoryzacji

- Zmiana jednej odpowiedzialności nie wymaga dotykania pozostałych.
- Obliczenia można sprawdzić bez pliku.
- Klasy są krótsze i łatwiejsze do zrozumienia oraz ponownego użycia.

## Zadanie dla studenta

Dodaj do klasy `KalkulatorStatystyk` metodę `Rozstep(double[] dane)`, która zwraca różnicę między maksimum a minimum, i wypisz jej wynik w `After/Program.cs`. Zadanie wykonaj tak, aby nie zmieniać klas `CzytnikPomiarow` ani `ZapisDoPliku`.

## Pytanie kontrolne

Który element wariantu After trzeba zmienić, jeśli dane wejściowe będą oddzielone średnikami zamiast nowych wierszy? Uzasadnij odpowiedź.
