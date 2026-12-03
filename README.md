# Laboratorium 09 — Tablice 2D i mapa lochu (`DungeonMap`)

Rozwiązania zadań 1–7 oparte na starterze `PJMPR/pprg-lab01-template`. Kod podzielono na bibliotekę logiki domenowej (`FirstDungeonMap.Core`) oraz aplikację konsolową i warstwę prezentacji (`FirstDungeonMap.App`), z zachowaniem jednokierunkowej zależności `FirstDungeonMap.App -> FirstDungeonMap.Core` oraz konwencji indeksowania `map[y, x]`.

## Struktura projektu

```text
pprg-lab01-template/
├── .gitignore
├── README.md
└── src/
    └── DungeonMap/
        ├── DungeonMap.slnx
        ├── FirstDungeonMap.App/
        │   ├── FirstDungeonMap.App.csproj
        │   ├── Program.cs                 — menu (1–7) oraz metody Task1()–Task7()
        │   └── UI/
        │       └── MapRenderer.cs         — wyświetlanie mapy z nakładką '@' oraz legendy
        └── FirstDungeonMap.Core/
            ├── FirstDungeonMap.Core.csproj
            └── Maps/
                └── DungeonMap.cs          — tworzenie map, granice, wyszukiwanie i walidacja
```

## Budowanie i uruchamianie

```powershell
dotnet build .\src\DungeonMap\DungeonMap.slnx
dotnet run --project .\src\DungeonMap\FirstDungeonMap.App\FirstDungeonMap.App.csproj
```

Po uruchomieniu należy wpisać numer zadania `1`–`7`.

---

## Podsumowanie zaimplementowanych metod

### `FirstDungeonMap.Core.Maps.DungeonMap`
- `Create(int width, int height)` — tworzy tablicę `new char[height, width]`, odrzuca wymiary `< 3` (`ArgumentOutOfRangeException`) i wypełnia krawędzie `#` oraz wnętrze `.` przy użyciu `GetLength(0)` i `GetLength(1)`.
- `CreateSample()` — buduje przykładową mapę `12 × 7` z wyjściem `>`, ścianami wewnętrznymi `#` i skarbem `$`.
- `CreateCartographerMap()` — buduje prostokątną mapę `20 × 10` do Zadania 7 z dwiema wewnętrznymi ścianami utworzonymi pętlami i pozostawionymi przejściami `.`, jednym wyjściem `>` oraz dwoma skarbami `$`.
- `IsInside(char[,] map, int x, int y)` — sprawdza cztery granice (`0 <= x < map.GetLength(1)` oraz `0 <= y < map.GetLength(0)`).
- `IsWalkable(char[,] map, int x, int y)` — sprawdza najpierw `IsInside(map, x, y)`, a dopiero potem `map[y, x] != '#'`.
- `CountSymbol(char[,] map, char symbol)` — liczy wystąpienia znaku zagnieżdżonymi pętlami (bez LINQ).
- `TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)` — wyszukuje pierwsze wystąpienie symbolu wierszami w kolejności `(x, y)` lub zwraca `false, -1, -1`.
- `ValidateMap(char[,] map, int playerX, int playerY)` — wykrywa pięć błędów: brak wyjścia, więcej niż jedno wyjście, brak skarbów, gracza poza mapą oraz gracza na ścianie.

### `FirstDungeonMap.App.UI.MapRenderer`
- `Print(char[,] map, int playerX = -1, int playerY = -1)` — renderuje tablicę wierszami w konwencji `map[y, x]`; dla `x == playerX && y == playerY` wypisuje `@` wyłącznie jako nakładkę bez modyfikacji tablicy.
- `PrintLegend()` — wypisuje legendę symboli (`#`, `.`, `@`, `>`, `$`).

### `FirstDungeonMap.App.Program`
- `Task1()` — wyświetla tablicę `4 × 5` dwiema pętlami, wypisuje `map.Length`, wymiary z `GetLength(0)`/`GetLength(1)` oraz pole `(3, 1)` (`map[1, 3]`).
- `Task2()` — generuje prostokątne mapy `12 × 7`, `8 × 5` oraz `20 × 4` jednym warunkiem krawędziowym.
- `Task3()` — wywołuje `DungeonMap.Create(12, 7)`, dodaje wyjście `>`, skarb `$` i ściany wewnętrzne `#`, wyświetla mapę oraz legendę, a także demonstruje odrzucenie wymiaru `< 3`.
- `Task4()` — wyświetla gracza `@` jako nakładkę na podłodze `(2, 2)` oraz na wyjściu `(10, 1)` i weryfikuje, że w tablicy `map` pozostają `.` oraz `>`.
- `Task5()` — testuje `IsInside` i `IsWalkable` dla wszystkich siedmiu par współrzędnych (`(2, 2)`, `(0, 0)`, `(-1, 2)`, `(2, -1)`, `(12, 3)`, `(3, 7)`, `(10, 1)`).
- `Task6()` — liczy symbole na mapie `12 × 7`, sprawdza sumę względem `map.Length`, znajduje `>` oraz testuje brak `!` (`false, -1, -1`).
- `Task7()` — projekt „Kartograf lochu”: generuje mapę `20 × 10`, wyświetla mapę z nakładką `@`, raportuje statystyki i walidację, wykonuje scenariusze testowe oraz bezpiecznie sprawdza pole podane przez użytkownika (`x`, `y`).

---

## Odpowiedzi z eksperymentów (Zadania 1, 3, 4 i 5)

### Zadanie 1 — zamiana `map[y, x]` na `map[x, y]`
- **Obserwacja:** przy granicach pętli `y < map.GetLength(0)` (`0..3`) i `x < map.GetLength(1)` (`0..4`) wywołanie `map[x, y]` kończy się wyjątkiem `System.IndexOutOfRangeException`, gdy `x == 4` (ponieważ pierwszy wymiar ma tylko indeksy `0..3`).
- **Dlaczego mapa prostokątna lepiej ujawnia pomyłkę niż kwadratowa?** Na mapie kwadratowej (np. `5 × 5`) oba wymiary mają ten sam zakres indeksów `0..4`, więc zamiana `map[x, y]` nie wywoła błędu kompilacji ani wyjątku — po prostu po cichu transponuje mapę (zamieni wiersze z kolumnami). Mapa prostokątna (`4 × 5`) od razu wykracza poza zakres indeksu i natychmiast ujawnia błąd.

### Zadanie 3 — pytania projektowe o `Create` i `Print`
- **Dlaczego `Create` zwraca `char[,]`, a `Print` zwraca `void`?** `Create` należy do `Core` i tworzy dane świata (tablicę), które zwraca do dalszego użycia. `Print` należy do `App` i wykonuje efekt uboczny (wypisanie na konsolę), nie tworząc nowych danych.
- **Czy `Print` powinno zmieniać mapę?** Nie — metoda renderująca odpowiada wyłącznie za odczyt i prezentację stanu.
- **Co stanie się po `map[4, 12]` dla szerokości `12`?** Rzucony zostanie wyjątek `IndexOutOfRangeException`, ponieważ kolumny są indeksowane od `0` do `11`.
- **Dlaczego szerokość to `GetLength(1)`?** Tworzymy tablicę jako `new char[height, width]`, więc wymiar `0` to wysokość (liczba wierszy `y`), a wymiar `1` to szerokość (liczba kolumn `x`).

### Zadanie 4 — gracz jako nakładka
- Gdy gracz stoi na `(2, 2)`, na ekranie w tym miejscu widać `@`, ale `map[2, 2]` w tablicy nadal zawiera `.`.
- Gdy gracz stoi na wyjściu `(10, 1)`, na ekranie widać `@`, ale `map[1, 10]` nadal zawiera `>`. Warstwa prezentacji (`MapRenderer`) nie nadpisuje danych terenu.

### Zadanie 5 — odczyt tablicy przed sprawdzeniem granic
- **Nazwa wyjątku:** po tymczasowym odczytaniu `map[y, x]` przed wywołaniem `IsInside` dla współrzędnych `(-1, 2)` program przerywa działanie z wyjątkiem **`System.IndexOutOfRangeException`** (`Index was outside the bounds of the array.`).
- Warunek z operatorem `&&` ewaluuje się od lewej do prawej (leniwa ewaluacja), dlatego `IsInside(map, x, y) && map[y, x] != '#'` bezpiecznie zatrzymuje sprawdzanie na pierwszym członie dla współrzędnych spoza mapy.

---

## Wykonane scenariusze testowe (Zadanie 7)

Wszystkie poniższe scenariusze zostały uruchomione i zweryfikowane bez wyjątków:
1. Poprawna mapa prostokątna `20 × 10` (`200` pól) — walidacja przechodzi bez błędów (`Mapa jest poprawna.`).
2. Narożnik mapy `(0, 0)` — `IsInside = True`, `IsWalkable = False`, znak `'#'`.
3. Pole startowe gracza `(2, 7)` — `IsInside = True`, `IsWalkable = True`, znak `'.'`.
4. Pole wyjścia `(18, 1)` — `IsInside = True`, `IsWalkable = True`, znak `'>'`.
5. Współrzędne ujemne `(-1, 2)` — `IsInside = False`, `IsWalkable = False` (brak odczytu tablicy).
6. `x` równe szerokości `(20, 3)` — `IsInside = False`, `IsWalkable = False`.
7. `y` równe wysokości `(3, 10)` — `IsInside = False`, `IsWalkable = False`.
8. Weryfikacja, że pole pod graczem `map[7, 2]` nie zawiera `'@'` (zawiera `'.'`).
9. Walidacja mapy bez wyjścia oraz mapy z dwoma wyjściami — wykrycie obu błędów przez `ValidateMap`.
10. Walidacja mapy bez skarbów, z graczem poza mapą `(-1, 0)` oraz z graczem na ścianie `(0, 0)`, a także interaktywne sprawdzenie pól `(18, 1)`, `(20, 3)` oraz błędnych danych tekstowych (`abc`).

---

## Przykładowy wynik działania konsoli

### Zadanie 1 i Zadanie 6
```text
=== PIERWSZA MAPA LOCHU ===
Wybierz zadanie 1–7:
#####
#..>#
#...#
#####
Liczba wszystkich pól (Length): 20
Mapa ma 4 wiersze i 5 kolumn.
Symbol na polu (3, 1) -> map[1, 3]: >
```

```text
############
#.........>#
#.@........#
#...##.....#
#.......$..#
#..........#
############
Legenda: # ściana | . podłoga | @ gracz | > wyjście | $ skarb

Rozmiar: 12 × 7
Ściany: 36
Podłoga: 46
Skarby: 1
Wyjścia: 1
Suma symboli: 84 (map.Length = 84)
Wyjście: x=10, y=1
Szukanie '!': znaleziono=False, x=-1, y=-1
```

### Zadanie 7 („Kartograf lochu”)
```text
=== KARTOGRAF LOCHU ===
####################
#.................>#
#...$..#...........#
#......#...........#
#..................#
#......#...##.###..#
#......#.......$...#
#.@....#...........#
#..................#
####################
Legenda: # ściana | . podłoga | @ gracz | > wyjście | $ skarb

=== RAPORT MAPY ===
Rozmiar: 20 × 10 (200 pól)
Ściany (#): 66 | Podłoga (.): 131 | Wyjścia (>): 1 | Skarby ($): 2
Suma policzonych symboli: 200 (zgodna z map.Length = 200)
Gracz: x=2, y=7 (start dostępny: True, znak w map[7, 2]: '.')
Wyjście: x=18, y=1
Mapa jest poprawna.

=== SCENARIUSZE TESTOWE ===
Pole (0, 0): wewnątrz=True, dostępne=False, znak='#'
Pole (2, 7): wewnątrz=True, dostępne=True, znak='.'
Pole (18, 1): wewnątrz=True, dostępne=True, znak='>'
Pole (-1, 2): wewnątrz=False, dostępne=False, znak=poza mapą
Pole (20, 3): wewnątrz=False, dostępne=False, znak=poza mapą
Pole (3, 10): wewnątrz=False, dostępne=False, znak=poza mapą
Pole pod graczem nie zawiera '@': True (znak: '.')
Walidacja [Brak wyjścia]: Brak wyjścia ('>') na mapie.
Walidacja [Dwa wyjścia]: Więcej niż jedno wyjście ('>') na mapie: znaleziono 2.
Walidacja [Brak skarbów]: Brak skarbów ('$') na mapie.
Walidacja [Gracz poza mapą (-1, 0)]: Gracz (-1, 0) znajduje się poza mapą.
Walidacja [Gracz na ścianie (0, 0)]: Gracz (0, 0) znajduje się na ścianie ('#').

=== SPRAWDŹ DOWOLNE POLE ===
Podaj współrzędną x: 18
Podaj współrzędną y: 1
Pole (18, 1) zawiera znak '>' (dostępne do wejścia: True).
```
