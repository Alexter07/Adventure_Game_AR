
using static AdventureGame.Room;

namespace AdventureGame;

// Represents the player exploring the dungeon.
public class Player
{
	// Stores the player's current location.
	// Only the Player class can modify it directly.
	public Room CurrentRoom { get; private set; }

	// Constructor: places the player in the starting room.
	public Player(Room startingRoom)
	{
		CurrentRoom = startingRoom ??
				throw new ArgumentNullException(nameof(startingRoom));
	}

	// Attempts to move the player in a given direction.
	// Returns true on success or false on failure.
	public bool TryMove(string direction, out string message)
	{
		// Checks whether the direction is valid.
		if (direction != NORTH && direction != SOUTH &&
				direction != EAST && direction != WEST)
		{
			message = $"Unknown direction {direction}. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.";
			return false;
		}

		// Finds the room in the selected direction.
		Room? destination = CurrentRoom.GetNeighbor(direction);

		// Prevents movement if there is no exit.
		if (destination is null)
		{
			message = $"There is no exit {direction} from {CurrentRoom.Name}.";
			return false;
		}

		// Updates the player's location after successful validation.
		CurrentRoom = destination;
		message = $"You move {direction} to {CurrentRoom.Name}.";
		return true;
	}
}
