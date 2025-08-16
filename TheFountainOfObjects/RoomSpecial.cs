using ConsoleImage;
using TheFountainOfObjects;

internal class RoomSpecial : IRoom 
{	
	public virtual void GetFeedback(bool isPlayerOn) { }
	
    public virtual void Use() => Game.PrintText("Nothing append...");

    public virtual Point GetCardRepresentation() => Game.UnknownTile;
}
