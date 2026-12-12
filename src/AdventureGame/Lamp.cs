namespace AdventureGame;

// A specialized Item that can provide light.
public class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description) : base(name, description)
	{

	}

	public string Toggle(Player player)
	{
		// Switch the lamp to its opposite state.
		IsOn = !IsOn;

		if (IsOn) { return "The Lamp is now on."; }

		return Program.HasLight(player)
			? "The Lamp is now off."
			: "The Lamp is now off." + System.Environment.NewLine + "The room falls dark.";
	}

	// Specialized use preserves the existing lamp toggle.
	public override bool TryUse(Player player, string? target, out string message)
	{
		if (target is not null)
		{
			message = "The Lamp does not accept a target.";
			return false;
		}


		message = Toggle(player);
		return true;
	}
}
