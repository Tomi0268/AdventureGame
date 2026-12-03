namespace AdventureGame;

public class InventoryCommand : NoArgumentCommand
{
    public override string Verb => ICommand.INVENTORY;

    public override void Execute(Player player, string target)
    {
        Program.ShowInventory(player);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You rummage through your belongings looking for something, but something else finds you first.";
    }
}
