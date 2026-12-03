namespace AdventureGame;

public class TakeCommand : ICommand
{
    public string Verb => ICommand.TAKE;

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length >= 2)
        {
            message = string.Empty;
            return true;
        }

        message = $"Use {Verb} followed by an item name.";
        return false;
    }

    public void Execute(Player player, string target)
    {
        if (!player.TryTake(target, out string message))
        {
            // Levers, doors and chests are visible but are not Items, so say why TAKE fails.
            string? fixture = player.CurrentRoom.FindInteractable(target)?.Name
                ?? player.CurrentRoom.FindOpenable(target)?.Name;

            if (fixture is not null)
            {
                message = $"The {fixture} cannot be taken.";
            }
        }

        Console.WriteLine(message);
    }

    public string DescribeInterruptedAttempt()
    {
        return "You reach into the blackness. Something reaches back.";
    }
}
