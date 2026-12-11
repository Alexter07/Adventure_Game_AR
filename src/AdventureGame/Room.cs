
namespace AdventureGame;

// Represents a room inside the dungeon.
public class Room
{
    // Constants representing the four movement directions.
    public const string NORTH = "NORTH";
    public const string SOUTH = "SOUTH";
    public const string EAST = "EAST";
    public const string WEST = "WEST";

    // Basic room information.
    public string Name { get; }
    public string Description { get; set; }

    // References to neighboring rooms.
    // Null means there is no exit in that direction.
    public Room? North { get; private set; }
    public Room? South { get; private set; }
    public Room? East { get; private set; }
    public Room? West { get; private set; }

    // Constructor: initializes the room.
    public Room(string name, string description)
    {
        Name = name;
        Description = description;
    }

    // Returns the neighboring room in the selected direction.
    public Room? GetNeighbor(string direction)
    {
        return direction switch
        {
            NORTH => North,
            SOUTH => South,
            EAST => East,
            WEST => West,
            _ => null
        };
    }

    // Returns the opposite direction for a two-way connection.
    public static string GetReciprocalDirection(string direction)
    {
        return direction switch
        {
            NORTH => SOUTH,
            SOUTH => NORTH,
            EAST => WEST,
            WEST => EAST,
            _ => throw new ArgumentException(
                $"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.",
                nameof(direction))
        };
    }

    // Connects two rooms in opposite directions.
    public void Connect(string direction, Room room)
    {
        // Prevents connections to nonexistent rooms.
        ArgumentNullException.ThrowIfNull(room, nameof(room));

        // Prevents a room from connecting to itself.
        if (ReferenceEquals(this, room))
        {
            throw new InvalidOperationException(
                "A room cannot be its own neighbor.");
        }

        string reciprocalDirection = GetReciprocalDirection(direction);

        Room? thereFromHere = this.GetNeighbor(direction);
        Room? hereFromThere = room.GetNeighbor(reciprocalDirection);

        // Prevents overwriting existing connections.
        if (thereFromHere is not null || hereFromThere is not null)
        {
            throw new InvalidOperationException(
                "One or both rooms have a preexisting connection.");
        }

        // Establishes the connection on both sides.
        this.SetNeighbor(direction, room);
        room.SetNeighbor(reciprocalDirection, this);
    }

    // Privately assigns a neighboring room.
    private void SetNeighbor(string direction, Room neighbor)
    {
        switch (direction)
        {
            case NORTH: North = neighbor; break;
            case SOUTH: South = neighbor; break;
            case EAST: East = neighbor; break;
            case WEST: West = neighbor; break;
            default:
                throw new ArgumentException(
                $"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.",
                nameof(direction));
        }
    }
}
