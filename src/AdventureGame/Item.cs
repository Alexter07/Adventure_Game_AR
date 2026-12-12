namespace AdventureGame;
public class Item
{
    // Read-only item information.
    public string Name { get; }
    public string Description { get; }
    public Item(string name, string description)
    {
        // Reject invalid item names.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Item name cannot be blank.", nameof(name));
        }
        Name = name;
        Description = description;
    }

	// Ordinary items reject use unless a subclass overrides this method.
	public virtual bool TryUse(Player player, string? target, out string message)
	{
		message = $"You cannot use the {Name}.";
		return false;
	}
}
