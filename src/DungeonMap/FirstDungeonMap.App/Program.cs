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
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();
    }
}
