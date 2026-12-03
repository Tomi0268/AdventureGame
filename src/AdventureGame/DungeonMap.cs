using System.Text;
using static AdventureGame.Room;

namespace AdventureGame;

public static class DungeonMap
{
    public const string LEGEND = "Map (* = you are here, ? = unexplored, # = closed door):";

    private const string OPEN_EAST_WEST = "-----";
    private const string CLOSED_EAST_WEST = "--#--";
    private const string NO_EAST_WEST = "     ";

    public static string Render(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        Dictionary<(int X, int Y), Room> cells = LayOut(player);

        int labelWidth = cells.Values.Max(room => Label(player, room).Length);
        int boxWidth = labelWidth + 2;
        int minX = cells.Keys.Min(cell => cell.X);
        int maxX = cells.Keys.Max(cell => cell.X);
        int minY = cells.Keys.Min(cell => cell.Y);
        int maxY = cells.Keys.Max(cell => cell.Y);

        StringBuilder map = new StringBuilder();
        map.AppendLine(LEGEND);

        for (int y = minY; y <= maxY; y++)
        {
            StringBuilder roomLine = new StringBuilder();
            StringBuilder passageLine = new StringBuilder();

            for (int x = minX; x <= maxX; x++)
            {
                cells.TryGetValue((x, y), out Room? room);

                roomLine.Append(room is null
                    ? new string(' ', boxWidth)
                    : "[" + Label(player, room).PadRight(labelWidth) + "]");

                if (x < maxX)
                {
                    cells.TryGetValue((x + 1, y), out Room? east);
                    roomLine.Append(Passage(player, room, EAST, east, OPEN_EAST_WEST, CLOSED_EAST_WEST, NO_EAST_WEST));
                }

                cells.TryGetValue((x, y + 1), out Room? south);
                string vertical = Passage(player, room, SOUTH, south, "|", "#", " ");
                passageLine.Append(new string(' ', boxWidth / 2));
                passageLine.Append(vertical);
                passageLine.Append(new string(' ', boxWidth - boxWidth / 2 - 1));
                passageLine.Append(NO_EAST_WEST);
            }

            map.AppendLine(roomLine.ToString().TrimEnd());

            if (y < maxY)
            {
                map.AppendLine(passageLine.ToString().TrimEnd());
            }
        }

        return map.ToString();
    }

    // Places every visited room, plus the unvisited rooms next to them, on a grid.
    // The search only continues through visited rooms, so unexplored areas stay hidden.
    private static Dictionary<(int X, int Y), Room> LayOut(Player player)
    {
        Dictionary<(int X, int Y), Room> cells = new Dictionary<(int X, int Y), Room>();
        Dictionary<Room, (int X, int Y)> positions = new Dictionary<Room, (int X, int Y)>(ReferenceEqualityComparer.Instance);
        Queue<Room> pending = new Queue<Room>();

        cells[(0, 0)] = player.CurrentRoom;
        positions[player.CurrentRoom] = (0, 0);
        pending.Enqueue(player.CurrentRoom);

        while (pending.Count > 0)
        {
            Room room = pending.Dequeue();
            (int x, int y) = positions[room];

            foreach ((string direction, int dx, int dy) in new[] { (NORTH, 0, -1), (SOUTH, 0, 1), (EAST, 1, 0), (WEST, -1, 0) })
            {
                Room? neighbor = room.GetNeighbor(direction);

                if (neighbor is null || positions.ContainsKey(neighbor))
                {
                    continue;
                }

                (int X, int Y) cell = (x + dx, y + dy);

                if (cells.ContainsKey(cell))
                {
                    continue;
                }

                cells[cell] = neighbor;
                positions[neighbor] = cell;

                if (player.HasVisited(neighbor))
                {
                    pending.Enqueue(neighbor);
                }
            }
        }

        return cells;
    }

    private static string Label(Player player, Room room)
    {
        if (!player.HasVisited(room))
        {
            return "?";
        }

        return ReferenceEquals(room, player.CurrentRoom) ? room.Name + "*" : room.Name;
    }

    private static string Passage(Player player, Room? room, string direction, Room? other,
        string open, string closed, string none)
    {
        if (room is null || other is null || !ReferenceEquals(room.GetNeighbor(direction), other))
        {
            return none;
        }

        if (!player.HasVisited(room) && !player.HasVisited(other))
        {
            return none;
        }

        Door? door = room.GetDoor(direction);
        return door is not null && !door.IsOpen ? closed : open;
    }
}
