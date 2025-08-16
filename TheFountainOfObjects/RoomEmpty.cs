using ConsoleImage;
using TheFountainOfObjects;

internal class RoomEmpty : IRoom 
{
	public void GetFeedback(bool isPlayerOn) { }
	public void Use() => Game.PrintText("Him - Nothing append...");

	public Point GetCardRepresentation() => Game.EmptyTile;
}
