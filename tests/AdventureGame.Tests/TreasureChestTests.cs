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
}
