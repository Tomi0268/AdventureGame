namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class LeverTests
{
    [Fact]
    public void Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip()
    {
        Room storage = new Room("Storage", "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);
        storage.PlaceLever(lever);
        Player player = new Player(storage);

        Assert.Null(storage.GetNeighbor(Room.NORTH));
        Assert.Null(workshop.GetNeighbor(Room.SOUTH));
        Assert.False(lever.IsActivated);
        Assert.False(player.TryMove(Room.NORTH, out _));
        Assert.Same(storage, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);

        Assert.True(lever.TryActivate(out string enabled));
        Assert.Equal("You pull the Lever. A new passage opens to the NORTH.", enabled);
        Assert.True(lever.IsActivated);
        Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
        Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));
        Assert.Same(storage, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);

        Assert.False(lever.TryActivate(out string repeated));
        Assert.Equal("The Lever has already opened the passage.", repeated);
        Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
        Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));

        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Equal(Room.SOUTH, player.ReturnDirection);
        Assert.True(player.TryMove(Room.SOUTH, out _));
        Assert.Same(storage, player.CurrentRoom);
        Assert.Equal(Room.NORTH, player.ReturnDirection);
    }

    [Fact]
    public void Lever_DirectActivationDoesNotRequirePlacement()
    {
        Room storage = new Room("Storage", "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Lever lever = new Lever("Lever", storage, workshop, Room.NORTH);

        Assert.Null(storage.FindLever("Lever"));
        Assert.True(lever.TryActivate(out _));
        Assert.Same(workshop, storage.GetNeighbor(Room.NORTH));
        Assert.Same(storage, workshop.GetNeighbor(Room.SOUTH));
    }

    private static string Capture(Action action)
    {
        TextWriter original = Console.Out;
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetOut(output);
            action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return output.ToString();
    }
}
