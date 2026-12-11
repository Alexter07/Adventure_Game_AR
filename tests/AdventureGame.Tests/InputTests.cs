namespace AdventureGame.Tests;

public class InputTests
{
	// Tests capitalization and whitespace handling.
	[Theory]
	[InlineData(" north ", "NORTH")]
	[InlineData(" go   EaSt ", "GO   EAST")]
	[InlineData("look", "LOOK")]
	[InlineData("   ", "")]
	public void NormalizeInput_PreservesLesson01Behavior(string input, string expected)
	{
		Assert.Equal(expected, Program.NormalizeInput(input));
	}

	// Ensures that the game quits when input ends.
	[Fact]
	public void NormalizeInput_NullStillMapsToQuit()
	{
		Assert.Equal("QUIT", Program.NormalizeInput(null));
	}
}