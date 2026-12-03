using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                Console.Write(map[y, x]);
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Liczba wszystkich pól (Length): {map.Length}");
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
        Console.WriteLine($"Symbol na polu (3, 1) -> map[1, 3]: {map[1, 3]}");
    }

    private static void Task2()
    {
        const int width = 12;
        const int height = 7;
        char[,] map = FillBorderedMap(width, height);

        Console.WriteLine($"Mapa {width} × {height}:");
        MapRenderer.Print(map);

        Console.WriteLine();
        Console.WriteLine("Mapa 8 × 5:");
        MapRenderer.Print(FillBorderedMap(8, 5));

        Console.WriteLine();
        Console.WriteLine("Mapa 20 × 4:");
        MapRenderer.Print(FillBorderedMap(20, 4));
    }

    private static char[,] FillBorderedMap(int width, int height)
    {
        char[,] map = new char[height, width];

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                bool isBorder = y == 0 || y == map.GetLength(0) - 1 || x == 0 || x == map.GetLength(1) - 1;
                map[y, x] = isBorder ? '#' : '.';
            }
        }

        return map;
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        map[1, 10] = '>';
        map[4, 8] = '$';
        map[2, 4] = '#';
        map[3, 4] = '#';
        map[4, 4] = '#';
        map[3, 5] = '#';

        MapRenderer.Print(map);
        MapRenderer.PrintLegend();

        Console.WriteLine();
        try
        {
            DungeonMap.Create(2, 5);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Odrzucono zbyt mały wymiar mapy: {ex.Message}");
        }
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.CreateSample();

        Console.WriteLine($"Gracz na podłodze ({PlayerX}, {PlayerY}):");
        MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine($"Znak w tablicy map[{PlayerY}, {PlayerX}] pod graczem: {map[PlayerY, PlayerX]}");

        Console.WriteLine();
        const int exitX = 10;
        const int exitY = 1;
        Console.WriteLine($"Gracz na wyjściu ({exitX}, {exitY}):");
        MapRenderer.Print(map, exitX, exitY);
        Console.WriteLine($"Znak w tablicy map[{exitY}, {exitX}] pod graczem: {map[exitY, exitX]}");
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates =
        {
            { 2, 2 },
            { 0, 0 },
            { -1, 2 },
            { 2, -1 },
            { 12, 3 },
            { 3, 7 },
            { 10, 1 }
        };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();

        int walls = DungeonMap.CountSymbol(map, '#');
        int floor = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');
        int exits = DungeonMap.CountSymbol(map, '>');
        int totalCounted = walls + floor + treasures + exits;

        bool exitFound = DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY);
        bool missingFound = DungeonMap.TryFindSymbol(map, '!', out int missingX, out int missingY);

        Console.WriteLine();
        Console.WriteLine($"Rozmiar: {map.GetLength(1)} × {map.GetLength(0)}");
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floor}");
        Console.WriteLine($"Skarby: {treasures}");
        Console.WriteLine($"Wyjścia: {exits}");
        Console.WriteLine($"Suma symboli: {totalCounted} (map.Length = {map.Length})");
        Console.WriteLine(exitFound
            ? $"Wyjście: x={exitX}, y={exitY}"
            : "Wyjście: brak");
        Console.WriteLine($"Szukanie '!': znaleziono={missingFound}, x={missingX}, y={missingY}");
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateCartographerMap();
        const int playerX = 2;
        const int playerY = 7;

        Console.WriteLine("=== KARTOGRAF LOCHU ===");
        MapRenderer.Print(map, playerX, playerY);
        MapRenderer.PrintLegend();

        PrintMapReport(map, playerX, playerY);
        RunCartographerTests(map, playerX, playerY);
        PromptFieldInspection(map);
    }

    private static void PrintMapReport(char[,] map, int playerX, int playerY)
    {
        int width = map.GetLength(1);
        int height = map.GetLength(0);
        int walls = DungeonMap.CountSymbol(map, '#');
        int floor = DungeonMap.CountSymbol(map, '.');
        int exits = DungeonMap.CountSymbol(map, '>');
        int treasures = DungeonMap.CountSymbol(map, '$');
        int totalCounted = walls + floor + exits + treasures;
        bool hasExit = DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY);
        bool startWalkable = DungeonMap.IsWalkable(map, playerX, playerY);
        List<string> validationErrors = DungeonMap.ValidateMap(map, playerX, playerY);

        Console.WriteLine();
        Console.WriteLine("=== RAPORT MAPY ===");
        Console.WriteLine($"Rozmiar: {width} × {height} ({map.Length} pól)");
        Console.WriteLine($"Ściany (#): {walls} | Podłoga (.): {floor} | Wyjścia (>): {exits} | Skarby ($): {treasures}");
        Console.WriteLine($"Suma policzonych symboli: {totalCounted} (zgodna z map.Length = {map.Length})");
        Console.WriteLine($"Gracz: x={playerX}, y={playerY} (start dostępny: {startWalkable}, znak w map[{playerY}, {playerX}]: '{map[playerY, playerX]}')");
        Console.WriteLine(hasExit ? $"Wyjście: x={exitX}, y={exitY}" : "Wyjście: brak");

        if (validationErrors.Count == 0)
        {
            Console.WriteLine("Mapa jest poprawna.");
        }
        else
        {
            Console.WriteLine("Błędy walidacji mapy:");
            foreach (string error in validationErrors)
            {
                Console.WriteLine($"- {error}");
            }
        }
    }

    private static void RunCartographerTests(char[,] validMap, int playerX, int playerY)
    {
        Console.WriteLine();
        Console.WriteLine("=== SCENARIUSZE TESTOWE ===");

        int width = validMap.GetLength(1);
        int height = validMap.GetLength(0);

        int[,] testCoordinates =
        {
            { 0, 0 },
            { playerX, playerY },
            { 18, 1 },
            { -1, 2 },
            { width, 3 },
            { 3, height }
        };

        for (int i = 0; i < testCoordinates.GetLength(0); i++)
        {
            int x = testCoordinates[i, 0];
            int y = testCoordinates[i, 1];
            bool inside = DungeonMap.IsInside(validMap, x, y);
            bool walkable = DungeonMap.IsWalkable(validMap, x, y);
            string tileInfo = inside ? $"'{validMap[y, x]}'" : "poza mapą";
            Console.WriteLine($"Pole ({x}, {y}): wewnątrz={inside}, dostępne={walkable}, znak={tileInfo}");
        }

        Console.WriteLine($"Pole pod graczem nie zawiera '@': {validMap[playerY, playerX] != '@'} (znak: '{validMap[playerY, playerX]}')");

        char[,] noExitMap = CloneMap(validMap);
        noExitMap[1, 18] = '.';
        PrintValidationCase("Brak wyjścia", noExitMap, playerX, playerY);

        char[,] twoExitsMap = CloneMap(validMap);
        twoExitsMap[1, 17] = '>';
        PrintValidationCase("Dwa wyjścia", twoExitsMap, playerX, playerY);

        char[,] noTreasuresMap = CloneMap(validMap);
        noTreasuresMap[2, 4] = '.';
        noTreasuresMap[6, 15] = '.';
        PrintValidationCase("Brak skarbów", noTreasuresMap, playerX, playerY);

        PrintValidationCase("Gracz poza mapą (-1, 0)", validMap, -1, 0);
        PrintValidationCase("Gracz na ścianie (0, 0)", validMap, 0, 0);
    }

    private static void PrintValidationCase(string label, char[,] map, int playerX, int playerY)
    {
        List<string> errors = DungeonMap.ValidateMap(map, playerX, playerY);
        string summary = errors.Count == 0 ? "poprawna" : string.Join(" ", errors);
        Console.WriteLine($"Walidacja [{label}]: {summary}");
    }

    private static char[,] CloneMap(char[,] source)
    {
        char[,] copy = new char[source.GetLength(0), source.GetLength(1)];

        for (int y = 0; y < source.GetLength(0); y++)
        {
            for (int x = 0; x < source.GetLength(1); x++)
            {
                copy[y, x] = source[y, x];
            }
        }

        return copy;
    }

    private static void PromptFieldInspection(char[,] map)
    {
        Console.WriteLine();
        Console.WriteLine("=== SPRAWDŹ DOWOLNE POLE ===");
        Console.Write("Podaj współrzędną x: ");
        if (!int.TryParse(Console.ReadLine(), out int queryX))
        {
            Console.WriteLine("Niepoprawna współrzędna x — wpisz liczbę całkowitą.");
            return;
        }

        Console.Write("Podaj współrzędną y: ");
        if (!int.TryParse(Console.ReadLine(), out int queryY))
        {
            Console.WriteLine("Niepoprawna współrzędna y — wpisz liczbę całkowitą.");
            return;
        }

        if (DungeonMap.IsInside(map, queryX, queryY))
        {
            char symbol = map[queryY, queryX];
            bool walkable = DungeonMap.IsWalkable(map, queryX, queryY);
            Console.WriteLine($"Pole ({queryX}, {queryY}) zawiera znak '{symbol}' (dostępne do wejścia: {walkable}).");
        }
        else
        {
            Console.WriteLine($"Współrzędne ({queryX}, {queryY}) znajdują się poza mapą (dozwolony zakres: x=0..{map.GetLength(1) - 1}, y=0..{map.GetLength(0) - 1}).");
        }
    }
}
