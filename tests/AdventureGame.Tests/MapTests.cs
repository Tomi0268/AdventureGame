using static AdventureGame.ICommand;
using static AdventureGame.Room;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapTests
{
    private static string Play(params string[] commands)
    {
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        using StringReader input = new StringReader(string.Join(Environment.NewLine, commands));
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Program.Main();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        return output.ToString();
    }

    [Fact]
    public void Player_TracksVisitedRoomsOnceEach()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room storage = new Room("Storage", "A lit storeroom.");
        entrance.Connect(EAST, gallery);
        gallery.Connect(EAST, storage);
        Player player = new Player(entrance);

        Assert.True(player.HasVisited(entrance));
        Assert.False(player.HasVisited(gallery));

        player.TryMove(EAST, out _);
        player.TryMove(WEST, out _);
        player.TryMove(EAST, out _);

        Assert.Equal(new[] { entrance, gallery }, player.VisitedRooms);
        Assert.False(player.HasVisited(storage));
    }

    [Fact]
    public void Player_DoesNotVisitRoomBehindClosedDoor()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room cellar = new Room("Cellar", "A lit cellar.");
        entrance.Connect(SOUTH, cellar);
        entrance.AttachDoor(SOUTH, new Door("Wooden Door"));
        Player player = new Player(entrance);

        Assert.False(player.TryMove(SOUTH, out _));
        Assert.False(player.HasVisited(cellar));
    }

    [Fact]
    public void MapCommand_TakesNoArguments()
    {
        ICommand map = new MapCommand();

        Assert.Equal(MAP, map.Verb);
        Assert.True(map.HasValidArguments(new[] { MAP }, out _));
        Assert.False(map.HasValidArguments(new[] { MAP, "EXTRA" }, out string message));
        Assert.Equal("MAP takes no arguments.", message);
    }

    [Fact]
    public void Render_MarksCurrentRoomAndHidesUnvisitedNames()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room archive = new Room("Archive", "A dark archive.", false);
        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        Player player = new Player(entrance);

        string map = DungeonMap.Render(player);

        Assert.StartsWith(DungeonMap.LEGEND, map);
        Assert.Contains("[Entrance*]-----[?", map);
        Assert.DoesNotContain("Gallery", map);
        Assert.DoesNotContain("Archive", map);
    }

    [Fact]
    public void Render_ShowsVisitedRoomsInCompassLayout()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room archive = new Room("Archive", "A dark archive.", false);
        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        Player player = new Player(entrance);
        player.TryMove(EAST, out _);

        string[] lines = DungeonMap.Render(player).Split(Environment.NewLine);

        Assert.Equal("[Entrance]-----[Gallery*]", lines[3]);
        Assert.Equal("                    |", lines[2]);
        Assert.Equal("               [?       ]", lines[1]);
    }

    [Fact]
    public void Render_ShowsClosedDoorUntilOpened()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room cellar = new Room("Cellar", "A lit cellar.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        entrance.Connect(SOUTH, cellar);
        entrance.Connect(EAST, gallery);
        Door southDoor = new Door("Wooden Door");
        entrance.AttachDoor(SOUTH, southDoor);
        Item key = new Item("Iron Key", "A key.");
        entrance.AttachDoor(EAST, new Door("Iron Door", key));
        Player player = new Player(entrance);

        string closed = DungeonMap.Render(player);
        Assert.Contains("[Entrance*]--#--[?", closed);
        Assert.Contains("     #", closed);

        Assert.True(southDoor.TryOpen(player, out _));
        string opened = DungeonMap.Render(player);
        Assert.Contains("     |", opened);
        Assert.DoesNotContain("     #", opened);
    }

    [Fact]
    public void Render_ShowsLeverPassageOnlyAfterActivation()
    {
        Room storage = new Room("Storage", "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Lever lever = new Lever("Lever", storage, workshop, NORTH);
        storage.PlaceInteractable(lever);
        Player player = new Player(storage);

        string before = DungeonMap.Render(player);
        Assert.DoesNotContain("?", before.Replace(DungeonMap.LEGEND, ""));

        Assert.True(lever.TryInteract(out _));
        string after = DungeonMap.Render(player);
        Assert.Contains("[?       ]", after);
        Assert.Contains("[Storage*]", after);
    }

    [Fact]
    public void Map_InLitRoomShowsMapWithoutChangingState()
    {
        string output = Play("MAP", "LOOK", "QUIT");

        Assert.Contains(DungeonMap.LEGEND, output);
        Assert.Contains("[Entrance*]", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void Map_InUnlitDarknessSummonsGrue()
    {
        string output = Play("GO EAST", "GO NORTH", "MAP", "QUIT");

        Assert.Contains("You unfold your map, but it is far too dark to read.", output);
        Assert.Contains("A Grue devours you. You have been defeated.", output);
        Assert.DoesNotContain(DungeonMap.LEGEND, output);
        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    [Fact]
    public void Map_MalformedInDarknessIsRejectedSafely()
    {
        string output = Play("GO EAST", "GO NORTH", "MAP NOW", "QUIT");

        Assert.Contains("MAP takes no arguments.", output);
        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }
}
