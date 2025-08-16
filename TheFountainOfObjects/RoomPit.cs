using ConsoleImage;
using TheFountainOfObjects;

internal class RoomPit : IRoom
{
    public void GetFeedback(bool isPlayerOn) => Game.PrintText(isPlayerOn ? "Him - #!*%& \nYou - Hello?! Oh no! Not   Again": "Him - I feel a draft... \nBut I don't know where... \nYou - Watch out! there is \na pit nearby");

    public void Use() => Game.PrintText("Nothing append...");

    public Point GetCardRepresentation() => Game.PitTile;
}
