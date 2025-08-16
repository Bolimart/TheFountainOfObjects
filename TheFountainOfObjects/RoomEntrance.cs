using ConsoleImage;
using TheFountainOfObjects;

internal class RoomEntrance : RoomSpecial
{
    public override void GetFeedback(bool isPlayerOn) { if (isPlayerOn) Game.PrintText("Him - I see light coming   from the cavern entrance\nYou - I see you! You're notdone yet!" ); }

    public override Point GetCardRepresentation() => Game.EntranceTile;
}