using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class TreasureChestTests
{
    [Fact]
    public void Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Item key = new Item("Chest Key", "The correct key.");
        Item lookalike = new Item("Chest Key", "A different key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);
        hall.PlaceChest(chest);
        hall.PlaceItem(lookalike);
        Player player = new Player(hall);

        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, treasure));
        Assert.False(player.TryTake("Treasure", out _));
        Assert.False(player.TryTake("Treasure Chest", out _));
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(player.Carries(lookalike));
        Assert.False(chest.TryOpen(player, out string message));
        Assert.Contains("locked", message);
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.DoesNotContain(hall.Items, item => ReferenceEquals(item, treasure));
    }

    [Fact]
    public void Chest_OpeningReleasesSameItemOnceAndTakeMovesItToPlayer()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);
        hall.PlaceChest(chest);
        hall.PlaceItem(key);
        Player player = new Player(hall);
        IOpenable selected = chest;

        Assert.False(selected.TryOpen(player, out _));
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(selected.TryOpen(player, out string opened));
        Assert.Contains("Inner Hall", opened);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.Null(chest.ContainedTreasure);
        Assert.Single(hall.Items);
        Assert.Same(treasure, hall.Items[0]);
        Assert.True(player.Carries(key));
        Assert.False(selected.TryOpen(player, out string again));
        Assert.Contains("already open", again);
        Assert.Single(hall.Items);

        Assert.True(player.TryTake("Treasure", out _));
        Assert.Empty(hall.Items);
        Assert.True(player.Carries(treasure));
        Assert.True(player.Carries(key));
        Assert.Equal(2, player.Inventory.Count);
    }

    [Fact]
    public void Chest_UnplacedAndRemoteCallsCannotReleaseTreasure()
    {
        Room hall = new Room("Inner Hall", "A lit hall.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        hall.Connect(Room.WEST, gallery);
        Item key = new Item("Chest Key", "The correct key.");
        Item treasure = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", hall, key, treasure);
        hall.PlaceItem(key);
        Player player = new Player(hall);
        Assert.True(player.TryTake("Chest Key", out _));

        Assert.False(chest.TryOpen(player, out _));
        Assert.False(chest.IsOpen);
        hall.PlaceChest(chest);
        Assert.True(player.TryMove(Room.WEST, out _));
        Assert.False(chest.TryOpen(player, out _));
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Empty(hall.Items);
        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.True(chest.TryOpen(player, out _));
    }
}
