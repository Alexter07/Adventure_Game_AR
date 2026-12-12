
using static AdventureGame.ICommand;
using static AdventureGame.Room;
using System.Collections.Generic;

namespace AdventureGame;

// Controls the game's setup, input, and main loop.
public class Program
{
	// Available player commands.
	public const string QUIT = "QUIT";






	// Entry point: where the game begins.
	public static void Main()
	{
		// Creates the three dungeon rooms.
		Room entrance = new Room("Entrance",
				"A dry stone chamber with daylight spilling through the doorway.");

		Room gallery = new Room("Gallery",
				"A long gallery lined with faded banners.");

		Room archive = new Room("Archive", "An archive whose shelves hold dust-covered chronicles.", false);

		// Establishes two-way connections between rooms.
		entrance.Connect(EAST, gallery);
		gallery.Connect(NORTH, archive);

        // Creates and places the original collectible objects.
        Item oldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
        Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
        Item brassToken = new Item("Brass Token", "A square brass token etched with a small tower.");
        gallery.PlaceItem(oldCoin);
        gallery.PlaceItem(copperRing);
        archive.PlaceItem(brassToken);

		// Creates the player at the dungeon entrance.
		Player player = new Player(entrance);

		// Stores all gameplay commands through their shared interface.
		IReadOnlyList<ICommand> commands = new ICommand[]
		{
			new GoCommand(),
			new LookCommand(),
			new TakeCommand(),
			new DropCommand(),
			new InventoryCommand()
		};

		// Displays the game's introduction.
		Console.WriteLine("Adventure Game — Darkness and Grue Lab");
		Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {QUIT}.");

		ShowRoom(player.CurrentRoom);

		// Main game loop: repeats until the player quits.
		while (true)
		{
			Console.Write("> ");
			string normalized = NormalizeInput(Console.ReadLine());

			if (normalized.Length == 0)
			{
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
					$"{DROP} <item name>, {INVENTORY}, or {QUIT}.");
				continue;
			}

			string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			string verb = words[0];
			string target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : "";

			if (verb == QUIT)
			{
				if (words.Length != 1)
				{
					Console.WriteLine($"{QUIT} takes no arguments.");
					continue;
				}

				Console.WriteLine("You leave the dungeon.");
				break;
			}

			// Find the command object matching the input.
			ICommand? selected = FindCommand(verb, commands);

			if (selected is null)
			{
				Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
					$"{DROP} <item name>, {INVENTORY}, or {QUIT}.");
				continue;
			}

			if (!selected.HasValidArguments(words, out string syntaxMessage))
			{
				Console.WriteLine(syntaxMessage);
				continue;
			}

			// Check the shared darkness rule before executing.
			bool safeRetreat = verb == GO && target == player.ReturnDirection;

			if (!player.CurrentRoom.IsLit && !safeRetreat)
			{
				Console.WriteLine(selected.DescribeInterruptedAttempt());
				Console.WriteLine("A Grue devours you. You have been defeated.");
				break;
			}

			// Polymorphism: the selected object supplies its own execution.
			selected.Execute(player, target);
		}
	}

	// Removes surrounding spaces and converts input to uppercase.
	// If input ends, the game quits safely.
	public static string NormalizeInput(string? input)
	{
		return input?.Trim().ToUpperInvariant() ?? QUIT;
	}

	// Displays the room's information and available exits.
	public static void ShowRoom(Room room)
	{
		// Hide the room without changing its contents.
		if (!room.IsLit)
		{
			Console.WriteLine("It is dark. You cannot see the room or its contents.");
			return;
		}
		Console.WriteLine($"{room.Name}: {room.Description}");
		Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
		Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
		Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
		Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");
        // Lists the items currently in the room.
        if (room.Items.Count == 0)
        {
            Console.WriteLine("  Items: (none)");
            return;
        }
        string itemList = string.Join(", ", room.Items.Select(item => item.Name));
        Console.WriteLine($"  Items: {itemList}");
	}
    // Displays carried items and their descriptions.
    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: (empty)");
            return;
        }
        Console.WriteLine("Inventory:");
        foreach (Item item in player.Inventory)
        {
            Console.WriteLine($"  - {item.Name}: {item.Description}");
        }
    }

	// Searches the command collection by verb.
	private static ICommand? FindCommand(string verb, IReadOnlyList<ICommand> commands)
	{
		foreach (ICommand candidate in commands)
		{
			if (candidate.Verb == verb)
			{
				return candidate;
			}
		}

		return null;
	}
}
