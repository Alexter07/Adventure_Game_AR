namespace AdventureGame;

// Handles the GO command.
public class GoCommand : ICommand
{
	public string Verb => ICommand.GO;

	// Checks the input structure before execution.
	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 2)
		{
			message = string.Empty;
			return true;
		}

		message = $"Use {Verb} followed by one direction.";
		return false;
	}

	// Delegates the normal action to the game objects.
	public void Execute(Player player, string target)
	{
		bool moved = player.TryMove(target, out string message, out bool fatalEncounter);
		Console.WriteLine(message);

		if (moved)
		{
			Program.ShowRoom(player);
		}
		else if (!fatalEncounter)
		{
			Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
		}
	}

	// Describes the action interrupted by the Grue.
	public string DescribeInterruptedAttempt()
	{
		return "You rush blindly ahead and stumble upon an angry woken-up beast.";
	}
}
