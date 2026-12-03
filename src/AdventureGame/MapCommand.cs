namespace AdventureGame;

public class MapCommand : ICommand
{
    public string Verb => ICommand.MAP;

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length == 1)
        {
            message = string.Empty;
            return true;
        }

        message = $"{Verb} takes no arguments.";
        return false;
    }

    public void Execute(Player player, string target)
    {
        Console.Write(DungeonMap.Render(player));
    }

    public string DescribeInterruptedAttempt()
    {
        return "You unfold your map, but it is far too dark to read. Something nearby has no trouble seeing you.";
    }
}
