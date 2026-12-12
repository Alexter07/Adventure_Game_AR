
using static AdventureGame.Room;

namespace AdventureGame;

// Controls the game's setup, input, and main loop.
public class Program
{
	// Available player commands.
	public const string QUIT = "QUIT";
	public const string LOOK = "LOOK";
	public const string GO = "GO";
    public const string TAKE = "TAKE";
    public const string DROP = "DROP";
    public const string INVENTORY = "INVENTORY";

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
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, or {QUIT}.");
				continue;
			}
		
			string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			string command = words[0];
			string target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : "";
			string? syntaxError = null;
		
			// Phase 1: recognize the verb and check argument structure only.
			if (command == QUIT || command == LOOK || command == INVENTORY)
			{
				if (words.Length != 1)
				{
					syntaxError = $"{command} takes no arguments.";
				}
			}
			else if (command == GO)
			{
				if (words.Length != 2)
				{
					syntaxError = $"Use {GO} followed by one direction.";
				}
			}
			else if (command == TAKE || command == DROP)
			{
				if (words.Length < 2)
				{
					syntaxError = $"Use {command} followed by an item name.";
				}
			}
			else
			{
				syntaxError = $"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
					$"{DROP} <item name>, {INVENTORY}, or {QUIT}.";
			}
		
			if (syntaxError is not null)
			{
				Console.WriteLine(syntaxError);
				continue;
			}
		
			// Phase 2: identify safe exceptions and resolve the Grue hazard.
			bool safeInDarkness = command == QUIT || (command == GO && target == player.ReturnDirection);
			
			if (!player.CurrentRoom.IsLit && !safeInDarkness)
			{
				Console.WriteLine(DescribeGrueEncounter(command));
				Console.WriteLine("A Grue devours you. You have been defeated.");
				break;
			}
		
			// Phase 3: let existing domain operations decide normal success or failure.
			if (command == QUIT)
			{
				Console.WriteLine("You leave the dungeon.");
				break;
			}
			else if (command == LOOK)
			{
				ShowRoom(player.CurrentRoom);
			}
			else if (command == INVENTORY)
			{
				ShowInventory(player);
			}
			else if (command == GO)
			{
				bool moved = player.TryMove(target, out string message);
				Console.WriteLine(message);
			
				if (moved)
				{
					ShowRoom(player.CurrentRoom);
				}
				else
				{
					Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
				}
			}
			else if (command == TAKE)
			{
				player.TryTake(target, out string message);
				Console.WriteLine(message);
			}
			else if (command == DROP)
			{
				player.TryDrop(target, out string message);
				Console.WriteLine(message);
			}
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

	// Selects narration for the interrupted command.
	private static string DescribeGrueEncounter(string command)
	{
		if (command == GO)
		{
			return "You rush blindly ahead and stumble upon an angry woken-up beast.";
		}
	
		if (command == INVENTORY)
		{
			return "You rummage through your belongings looking for something, but something else finds you first.";
		}
	
		if (command == DROP)
		{
			return "You drop one of your belongings. The sound it makes echoes and serves as a beacon for the thing that lurks in the darkness.";
		}
	
		if (command == TAKE)
		{
			return "You reach into the blackness. Something reaches back.";
		}
	
		// if (command == LOOK)
		return "As you look into the darkness, the darkness stares back at you.";
	}
}
