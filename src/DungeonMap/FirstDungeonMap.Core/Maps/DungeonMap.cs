namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        if (width < 3)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "Szerokość mapy musi wynosić co najmniej 3.");
        }

        if (height < 3)
        {
            throw new ArgumentOutOfRangeException(nameof(height), "Wysokość mapy musi wynosić co najmniej 3.");
        }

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

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static char[,] CreateCartographerMap()
    {
        char[,] map = Create(20, 10);

        for (int y = 2; y <= 7; y++)
        {
            if (y != 4)
            {
                map[y, 7] = '#';
            }
        }

        for (int x = 11; x <= 16; x++)
        {
            if (x != 13)
            {
                map[5, x] = '#';
            }
        }

        map[1, 18] = '>';
        map[2, 4] = '$';
        map[6, 15] = '$';

        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        return x >= 0 && x < map.GetLength(1) && y >= 0 && y < map.GetLength(0);
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        return IsInside(map, x, y) && map[y, x] != '#';
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        int count = 0;

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == symbol)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == symbol)
                {
                    foundX = x;
                    foundY = y;
                    return true;
                }
            }
        }

        foundX = -1;
        foundY = -1;
        return false;
    }

    public static List<string> ValidateMap(char[,] map, int playerX, int playerY)
    {
        List<string> errors = new List<string>();
        int exitCount = CountSymbol(map, '>');
        int treasureCount = CountSymbol(map, '$');

        if (exitCount == 0)
        {
            errors.Add("Brak wyjścia ('>') na mapie.");
        }
        else if (exitCount > 1)
        {
            errors.Add($"Więcej niż jedno wyjście ('>') na mapie: znaleziono {exitCount}.");
        }

        if (treasureCount == 0)
        {
            errors.Add("Brak skarbów ('$') na mapie.");
        }

        if (!IsInside(map, playerX, playerY))
        {
            errors.Add($"Gracz ({playerX}, {playerY}) znajduje się poza mapą.");
        }
        else if (map[playerY, playerX] == '#')
        {
            errors.Add($"Gracz ({playerX}, {playerY}) znajduje się na ścianie ('#').");
        }

        return errors;
    }
}
