namespace AdventureGame;

public class MapCommand : NoArgumentCommand
{
    public override string Verb => ICommand.MAP;

    public override void Execute(Player player, string target)
    {
        Console.Write(DungeonMap.Render(player));
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You unfold your map, but it is far too dark to read. Something nearby has no trouble seeing you.";
    }
}
