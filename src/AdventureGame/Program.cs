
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
		Room storage = new Room("Storage", "A small storeroom with stacked wooden crates.");
		gallery.Connect(EAST, storage);
		// Workshop is initially disconnected.
		Room workshop = new Room("Workshop", "A quiet workshop lined with tools and benches.");
		Room innerHall = new Room("Inner Hall", "A quiet hall behind the workshop.");

		// Create the exact treasure instance used to check victory.
		Item chestKey = new Item("Chest Key", "A small brass key with a carved handle.");
		Item treasure = new Item("Treasure", "An ornate golden relic worth the journey.");
		TreasureChest chest = new TreasureChest("Treasure Chest", chestKey, treasure);

		innerHall.PlaceItem(chestKey);
		innerHall.PlaceChest(chest);

		// Creates and places the original collectible objects.
		Item oldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
		Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
		Item brassToken = new Item("Brass Token", "A square brass token etched with a small tower.");
		gallery.PlaceItem(oldCoin);
		gallery.PlaceItem(copperRing);
		archive.PlaceItem(brassToken);
		Lamp lamp = new Lamp("Lamp", "A sturdy oil lamp with a metal switch.");
		gallery.PlaceItem(lamp);
		Item ironKey = new Item("Iron Key", "A cold iron key with a square bow.");
		Door ironDoor = new Door("Iron Door", ironKey);
		archive.PlaceItem(ironKey);
		gallery.AttachDoor(EAST, ironDoor);

		// Creates a closed but unlocked door.
		Door woodenDoor = new Door("Wooden Door");
		entrance.AttachDoor(EAST, woodenDoor);

		// Place the mechanism that creates the new passage.
		Lever lever = new Lever("Lever", storage, workshop, NORTH);
		storage.PlaceInteractable(lever);
		// Connect the guarded passage before placing its guard.
		workshop.Connect(EAST, innerHall);
		Goblin goblin = new Goblin("Goblin", EAST);
		workshop.PlaceGoblin(goblin);

		// Place specialized items before the encounter.
		Weapon weapon = new Weapon("Weapon", "A balanced sword suited to fighting a Goblin.");
		Potion potion = new Potion("Potion", "A small vial of restorative medicine.");

		storage.PlaceItem(weapon);
		workshop.PlaceItem(potion);

		// Creates the player at the dungeon entrance.
		Player player = new Player(entrance);

		// Stores all gameplay commands through their shared interface.
		IReadOnlyList<ICommand> commands = new ICommand[]
		{
			new GoCommand(),
			new LookCommand(),
			new TakeCommand(),
			new DropCommand(),
			new InventoryCommand(),
			new UseCommand(),
			new OpenCommand(),
			new InteractCommand()
		};

		// Displays the game's introduction.
		Console.WriteLine("Adventure Game — Treasure and Victory");
		Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <object> [ON <target>], {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, {QUIT}.");

		Program.ShowRoom(player);

		// Main game loop: repeats until the player quits.
		while (true)
		{
			Console.Write("> ");
			string normalized = NormalizeInput(Console.ReadLine());

			if (normalized.Length == 0)
			{
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <object> [ON <target>], {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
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
				Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {USE} <object> [ON <target>], {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
				continue;
			}

			if (!selected.HasValidArguments(words, out string syntaxMessage))
			{
				Console.WriteLine(syntaxMessage);
				continue;
			}

			// Resolve darkness before commands, then check terminal health.
			bool interrupted = false;
			if (!HasLight(player))
			{
				bool safeRetreat = verb == GO && target == player.ReturnDirection;
				bool safeLampReactivation = verb == USE &&
	UseCommand.TryParseArguments(target, out string itemName, out string? targetName) &&
	targetName is null && player.FindItem(itemName) is Lamp p_lamp && !p_lamp.IsOn;

				if (!safeRetreat && !safeLampReactivation)
				{
					Console.WriteLine(selected.DescribeInterruptedAttempt());
					Console.WriteLine("A Grue devours you. You have been defeated.");
					player.Defeat();
					interrupted = true;
				}
			}

			if (!interrupted)
			{
				selected.Execute(player, target);
			}

			if (player.IsDefeated)
			{
				break;
			}

			if (player.Carries(treasure))
			{
				Console.WriteLine("You recovered the Treasure. Victory!");
				break;
			}
		}
	}

	// Removes surrounding spaces and converts input to uppercase.
	// If input ends, the game quits safely.
	public static string NormalizeInput(string? input)
	{
		return input?.Trim().ToUpperInvariant() ?? QUIT;
	}

	// Checks natural light and active lamps in inventory or the room.
	public static bool HasLight(Player player)
	{
		Room room = player.CurrentRoom;
		return room.IsLit ||
			player.Inventory.OfType<Lamp>().Any(lamp => lamp.IsOn) ||
			room.Items.OfType<Lamp>().Any(lamp => lamp.IsOn);
	}

	// Displays the room's information and available exits.
	public static void ShowRoom(Player player)
	{
		if (!HasLight(player))
		{
			Console.WriteLine("It is dark. You cannot see the room or its contents.");
			return;
		}

		Room room = player.CurrentRoom;
		Console.WriteLine($"{room.Name}: {room.Description}");
		Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
		Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
		Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
		Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");

		if (room.Items.Count == 0)
		{
			Console.WriteLine("  Items: (none)");
		}
		else
		{
			string itemList = string.Join(", ", room.Items.Select(item => item.Name));
			Console.WriteLine($"  Items: {itemList}");
		}

		foreach (string direction in new[] { NORTH, SOUTH, EAST, WEST })
		{
			Door? door = room.GetDoor(direction);
			if (door is not null)
			{
				string state = door.IsOpen ? "open" : door.IsLocked ? "locked" : "closed";
				Console.WriteLine($"  {direction} door: {door.Name} ({state})");
			}
		}
		// Display mechanisms and their current state.
		foreach (IInteractable interactable in room.Interactables)
		{
			Console.WriteLine($"  Mechanism: {interactable.Name} ({interactable.Status})");
		}

		foreach (Goblin goblin in room.Goblins)
		{
			Console.WriteLine($"  Creature: {goblin.Name}");
		}


		if (room.Chest is TreasureChest chest)
		{
			string state = chest.IsOpen ? "open" : chest.IsLocked ? "locked" : "closed";
			Console.WriteLine($"  Container: {chest.Name} ({state})");
		}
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
