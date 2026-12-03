namespace AdventureGame;

// Shared base for commands that are typed as a single word (LOOK, INVENTORY, MAP).
// It is abstract, so it cannot be created on its own: each subclass must supply
// its own Verb, Execute and DescribeInterruptedAttempt.
public abstract class NoArgumentCommand : ICommand
{
    public abstract string Verb { get; }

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

    public abstract void Execute(Player player, string target);

    public abstract string DescribeInterruptedAttempt();
}
