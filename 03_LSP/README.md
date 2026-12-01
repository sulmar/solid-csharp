# LSP – Liskov Substitution Principle (zasada podstawiania Liskov)

## Definicja

Obiekt klasy pochodnej (implementacji) powinien dać się użyć w miejsce obiektu typu bazowego bez zmiany poprawności programu. Implementacja musi przestrzegać kontraktu interfejsu, w tym tego, co nie jest zapisane w sygnaturze metody: nie może wprowadzać skutków ubocznych, których klient się nie spodziewa.

## Problem

Dwie implementacje tego samego interfejsu zachowują się inaczej. Klient, który zakłada zgodność z kontraktem, dostaje dane zmodyfikowane bez ostrzeżenia.

Kontrakt `INormalizacja`:

- przyjmuje niepustą tablicę poprawnych liczb,
- zwraca **nową** tablicę o tej samej długości,
- **nie modyfikuje** danych wejściowych,
- obsługuje tablicę zawierającą same zera.

## Wariant Before

Plik: `Before/Program.cs`

- `NormalizacjaMaxAbs` – poprawna: dzieli każdy element przez maksimum modułów i zwraca nową tablicę.
- `NormalizacjaWMiejscu` – niepoprawna: zapisuje wynik w tablicy wejściowej i zwraca **tę samą** tablicę.
- Program wypisuje dane przed normalizacją, wynik i oryginalne dane po normalizacji. Dla `NormalizacjaWMiejscu` oryginał to już `0.25, 0.5, 0.75, 1`.
- Metoda `SprawdzKontrakt` wykrywa naruszenie, rzuca `InvalidOperationException`, a Program wypisuje komunikat `Wykryto naruszenie kontraktu w NormalizacjaWMiejscu: dane wejściowe zostały zmodyfikowane.`

## Wariant After

Plik: `After/Program.cs`

- `NormalizacjaMaxAbs` – bez zmian, poprawna.
- `NormalizacjaZKopia` – poprawiona wersja dawnej `NormalizacjaWMiejscu`. Pracuje na kopii tablicy (`Clone`), więc oryginał pozostaje nietknięty.
- `NormalizacjaMinMax` – drugi poprawny algorytm: skalowanie do przedziału `[0, 1]`. Dla danych `2, 4, 6, 8` daje `0, 0.333, 0.667, 1`.
- Każda implementacja przechodzi `SprawdzKontrakt` i wypisuje `Kontrakt: OK`.

## Najważniejsze różnice w kodzie

| Aspekt | Before (`NormalizacjaWMiejscu`) | After (`NormalizacjaZKopia`) |
|---|---|---|
| Praca na danych | Bezpośrednio na tablicy wejściowej | Na kopii (`(double[])dane.Clone()`) |
| Wartość zwracana | Ta sama tablica (`return dane;`) | Nowa tablica |
| Dane wejściowe po wywołaniu | Zmienione | Bez zmian |
| Wynik kontroli | Naruszenie kontraktu | Kontrakt OK |

## Korzyści z refaktoryzacji

- Klient może bezpiecznie podstawić dowolną implementację `INormalizacja`.
- Kontrakt jest jawny i sprawdzalny, bez zewnętrznych bibliotek testowych.
- Błędy typu „cicha modyfikacja danych” zostają wykryte wcześnie.

## Zadanie dla studenta

Napisz klasę `NormalizacjaTaSamaTablica`, która implementuje `INormalizacja` i zwraca dokładnie tę samą tablicę, którą dostała (bez kopiowania). Dodaj ją do `After/Program.cs`, uruchom `SprawdzKontrakt` i sprawdź, czy zgłasza błąd z komunikatem „zwrócono tę samą tablicę zamiast nowej”. Zauważ, że ta implementacja nie modyfikuje danych wejściowych, więc złapie ją dopiero test tożsamości referencji.

## Pytanie kontrolne

Dlaczego `NormalizacjaWMiejscu` narusza LSP, mimo że dla danych `2, 4, 6, 8` zwraca poprawne wartości `0.25, 0.5, 0.75, 1`?
