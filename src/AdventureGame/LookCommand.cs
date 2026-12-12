namespace AdventureGame;

// Handles the LOOK command.
public class LookCommand : ICommand
{
	public string Verb => ICommand.LOOK;

	// Checks the input structure before execution.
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

	// Delegates the normal action to the game objects.
	public void Execute(Player player, string target)
	{
		Program.ShowRoom(player.CurrentRoom);
	}

	// Describes the action interrupted by the Grue.
	public string DescribeInterruptedAttempt()
	{
		return "As you look into the darkness, the darkness stares back at you.";
	}
}
