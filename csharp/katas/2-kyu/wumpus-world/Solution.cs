using System.Collections.Generic;
using System.Linq;

public static class WumpusWorld
{
    private const int Entrance = 1;
    private const int AllRooms = 0xFFFF;

    private static ILookup<int, int> PitLayouts { get; } = Enumerable.Range(1, AllRooms / 2)
        .Select(mask => mask << 1)
        .Where(mask => int.PopCount(mask) <= 3)
        .ToLookup(int.PopCount);

    public static bool Solve(char[][] cave)
    {
        var rooms = cave.SelectMany(row => row).ToArray();
        var pitCount = rooms.Count(room => room == 'P');
        var knowledge = new Knowledge(PitLayouts[pitCount].ToList());
        var visited = 0;
        var room = Entrance;

        while (room != 0 && !Contains(rooms, room, 'G'))
        {
            var neighbors = Neighbors(room);
            var wind = Contains(rooms, neighbors, 'P');
            var smell = Contains(rooms, neighbors, 'W');
            var danger = knowledge.UpdateDanger(neighbors, wind, smell);
            visited |= room;
            var reachable = Neighbors(visited) & ~visited & ~danger;
            room = reachable & -reachable;
        }

        return room != 0;
    }

    private static int Neighbors(int rooms)
    {
        const int leftColumn = 0x1111;
        const int rightColumn = 0x8888;
        var left = (rooms & ~leftColumn) >> 1;
        var right = (rooms & ~rightColumn) << 1;
        var up = rooms >> 4;
        var down = (rooms << 4) & AllRooms;

        return left | right | up | down;
    }

    private static bool Contains(char[] rooms, int mask, char target)
    {
        while (mask != 0 && rooms[int.TrailingZeroCount(mask)] != target)
        {
            mask &= mask - 1;
        }

        return mask != 0;
    }

    private sealed class Knowledge(List<int> pitLayouts)
    {
        private int PossibleWumpus { get; set; } = AllRooms ^ Entrance;
        private bool WumpusLocated => int.IsPow2(PossibleWumpus);

        public int UpdateDanger(int neighbors, bool wind, bool smell)
        {
            CheckSmell(neighbors, smell);
            pitLayouts.RemoveAll(pits =>
            {
                var predictsWind = (pits & neighbors) != 0;
                var leavesRoomForWumpus = (PossibleWumpus & ~pits) != 0;

                return predictsWind != wind || !leavesRoomForWumpus;
            });

            var possiblePits = 0;
            var possibleWumpus = 0;
            foreach (var pits in pitLayouts)
            {
                possiblePits |= pits;
                possibleWumpus |= PossibleWumpus & ~pits;
            }

            PossibleWumpus = possibleWumpus;
            if (WumpusLocated)
            {
                return possiblePits;
            }

            return possiblePits | PossibleWumpus;
        }

        private void CheckSmell(int neighbors, bool smell)
        {
            if (WumpusLocated)
            {
                return;
            }

            if (smell)
            {
                PossibleWumpus &= neighbors;
            }
            else
            {
                PossibleWumpus &= ~neighbors;
            }
        }
    }
}
