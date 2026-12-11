
using static AdventureGame.Room;

namespace AdventureGame;

// Controls the game's setup, input, and main loop.
public class Program
{
	// Available player commands.
	public const string QUIT = "QUIT";
	public const string LOOK = "LOOK";
	public const string GO = "GO";

	// Entry point: where the game begins.
	public static void Main()
	{
		// Creates the three dungeon rooms.
		Room entrance = new Room("Entrance",
				"A dry stone chamber with daylight spilling through the doorway.");

		Room gallery = new Room("Gallery",
				"A long gallery lined with faded banners.");

		Room archive = new Room("Archive",
				"An archive whose shelves hold dust-covered chronicles.");

		// Establishes two-way connections between rooms.
		entrance.Connect(EAST, gallery);
		gallery.Connect(NORTH, archive);

		// Creates the player at the dungeon entrance.
		Player player = new Player(entrance);

		// Displays the game's introduction.
		Console.WriteLine("Adventure Game — Movement Lab");
		Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {QUIT}.");

		ShowRoom(player.CurrentRoom);

		// Main game loop: repeats until the player quits.
		while (true)
		{
			Console.Write("> ");

			// Reads and normalizes the player's input.
			string normalized = NormalizeInput(Console.ReadLine());

			// Handles empty input.
			if (normalized.Length == 0)
			{
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, or {QUIT}.");
				continue;
			}

			// Separates the command from its arguments.
			string[] words = normalized.Split(
					(char[]?)null,
					StringSplitOptions.RemoveEmptyEntries);

			string command = words[0];

			// QUIT: ends the game.
			if (command == QUIT)
			{
				if (words.Length != 1)
				{
					Console.WriteLine($"{QUIT} takes no arguments.");
					continue;
				}

				Console.WriteLine("You leave the dungeon.");
				break;
			}

			// LOOK: displays the player's current room.
			if (command == LOOK)
			{
				if (words.Length != 1)
				{
					Console.WriteLine($"{LOOK} takes no arguments.");
					continue;
				}

				ShowRoom(player.CurrentRoom);
				continue;
			}

			// GO: attempts to move in the selected direction.
			if (command == GO)
			{
				// Requires exactly one direction.
				if (words.Length != 2)
				{
					Console.WriteLine($"Use {GO} followed by one direction: {NORTH}, {SOUTH}, {EAST}, or {WEST}.");
					continue;
				}

				string direction = words[1];

				// Delegates movement to the Player class.
				bool moved = player.TryMove(direction, out string message);
				Console.WriteLine(message);

				// Displays the new room if movement succeeds.
				if (moved)
				{
					ShowRoom(player.CurrentRoom);
				}
				else
				{
					Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
				}

				continue;
			}

			// Handles unrecognized commands.
			Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, or {QUIT}.");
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
		Console.WriteLine($"{room.Name}: {room.Description}");
		Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
		Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
		Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
		Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");
	}
}

