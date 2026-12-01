namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GoblinTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Defeat_TransitionsDirectlyToTerminalHealth(bool wounded)
    {
        Player player = new Player(new Room("Room", "A room."));
        if (wounded)
        {
            player.ReceiveGoblinAttack();
        }
        player.Defeat();
        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.True(player.IsDefeated);
    }

    [Fact]
    public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
    {
        Room storage = new Room("Storage", "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Room hall = new Room("Inner Hall", "A lit hall.");
        storage.Connect(Room.NORTH, workshop);
        workshop.Connect(Room.EAST, hall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);
        Player player = new Player(storage);

        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Equal(Room.SOUTH, player.ReturnDirection);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.False(player.IsDefeated);
        Assert.Same(goblin, workshop.FindGuard(Room.EAST));

        Assert.False(player.TryMove(Room.EAST, out string first));
        Assert.Contains("You are Wounded.", first);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.False(player.IsDefeated);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Equal(Room.SOUTH, player.ReturnDirection);

        Assert.False(player.TryMove(Room.EAST, out string second));
        Assert.Contains("You have been defeated.", second);
        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.True(player.IsDefeated);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Equal(Room.SOUTH, player.ReturnDirection);
    }

    [Fact]
    public void WoundedPlayer_CanLeaveThroughUnguardedExit()
    {
        Room storage = new Room("Storage", "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Room hall = new Room("Inner Hall", "A lit hall.");
        storage.Connect(Room.NORTH, workshop);
        workshop.Connect(Room.EAST, hall);
        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);
        Player player = new Player(workshop);

        Assert.False(player.TryMove(Room.EAST, out _));
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Null(player.ReturnDirection);
        Assert.True(player.TryMove(Room.SOUTH, out string moved));
        Assert.Contains("You move SOUTH to Storage.", moved);
        Assert.Same(storage, player.CurrentRoom);
        Assert.Equal(Room.NORTH, player.ReturnDirection);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.False(player.IsDefeated);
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
