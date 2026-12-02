using System;
using Xunit;

namespace AdventureGame.Tests;

public class ItemUseTests
{
    [Fact]
    public void VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback()
    {
        Room gallery = new Room("Gallery", "A lit gallery.");
        Lamp lamp = new Lamp("Lamp", "An oil lamp.");
        Item coin = new Item("Old Coin", "A worn coin.");
        gallery.PlaceItem(lamp);
        gallery.PlaceItem(coin);
        Player player = new Player(gallery);
        Assert.True(player.TryTake("Lamp", out _));
        Assert.True(player.TryTake("Old Coin", out _));

        Item selected = lamp;
        Assert.False(selected.TryUse(player, "Goblin", out _));
        Assert.False(lamp.IsOn);
        Assert.True(selected.TryUse(player, null, out _));
        Assert.True(lamp.IsOn);
        Assert.True(selected.TryUse(player, null, out _));
        Assert.False(lamp.IsOn);

        selected = coin;
        Assert.False(selected.TryUse(player, null, out string message));
        Assert.Contains("cannot use", message);
    }

    [Fact]
    public void Lamp_VirtualUseRejectsUncarriedLampAndPreservesOtherLight()
    {
        Room archive = new Room("Archive", "A dark archive.", false);
        Lamp lamp = new Lamp("Lamp", "An oil lamp.");
        Lamp spare = new Lamp("Spare Lamp", "Another oil lamp.");
        archive.PlaceItem(lamp);
        archive.PlaceItem(spare);
        Player player = new Player(archive);
        Item selected = lamp;
        Assert.False(selected.TryUse(player, null, out _));
        Assert.False(lamp.IsOn);
        Assert.True(player.TryTake("Lamp", out _));
        Assert.True(player.TryTake("Spare Lamp", out _));
        Assert.True(selected.TryUse(player, null, out _));
        Assert.True(spare.TryUse(player, null, out _));
        Assert.True(selected.TryUse(player, null, out string message));
        Assert.DoesNotContain("The room falls dark.", message);
        Assert.True(Program.HasLight(player));
        Assert.True(spare.TryUse(player, null, out message));
        Assert.Contains("The room falls dark.", message);
        Assert.False(Program.HasLight(player));
    }
}
