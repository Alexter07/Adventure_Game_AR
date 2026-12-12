namespace AdventureGame;

// Handles the INVENTORY command.
public class InventoryCommand : ICommand
{
	public string Verb => ICommand.INVENTORY;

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
		Program.ShowInventory(player);
	}

	// Describes the action interrupted by the Grue.
	public string DescribeInterruptedAttempt()
	{
		return "You rummage through your belongings looking for something, but something else finds you first.";
	}
}
