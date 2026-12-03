namespace AdventureGame;

public class LookCommand : NoArgumentCommand
{
    public override string Verb => ICommand.LOOK;

    public override void Execute(Player player, string target)
    {
        Program.ShowRoom(player);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "As you look into the darkness, the darkness stares back at you.";
    }
}
