namespace AdventureGame;

// Handles the TAKE command.
public class TakeCommand : ICommand
{
	public string Verb => ICommand.TAKE;

	// Checks the input structure before execution.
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

	// Delegates the normal action to the game objects.
	public void Execute(Player player, string target)
	{
		player.TryTake(target, out string message);
		Console.WriteLine(message);
	}

	// Describes the action interrupted by the Grue.
	public string DescribeInterruptedAttempt()
	{
		return "You reach into the blackness. Something reaches back.";
	}
}
