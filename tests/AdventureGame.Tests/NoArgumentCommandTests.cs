namespace AdventureGame.Tests;

public class NoArgumentCommandTests
{
    public static TheoryData<NoArgumentCommand> Commands => new TheoryData<NoArgumentCommand>
    {
        new LookCommand(),
        new InventoryCommand(),
        new MapCommand(),
    };

    [Fact]
    public void NoArgumentCommand_IsAbstract()
    {
        Assert.True(typeof(NoArgumentCommand).IsAbstract);
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public void SharedValidation_AcceptsOneWordAndRejectsExtras(NoArgumentCommand command)
    {
        Assert.True(command.HasValidArguments(new[] { command.Verb }, out _));
        Assert.False(command.HasValidArguments(new[] { command.Verb, "EXTRA" }, out string message));
        Assert.Equal($"{command.Verb} takes no arguments.", message);
    }
}
