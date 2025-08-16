using ConsoleImage;
using TheFountainOfObjects;

internal class RoomFountain : RoomSpecial
{
	public bool isActivated = false;
	public bool frame1 = false;
	
	public override void GetFeedback(bool isPlayerOn) 
	{ 
		if (isPlayerOn)
			Game.PrintText(isActivated ? "Him - I see the water      rushing out of the cave!\nThanks got it as been      reactivated!" : "Him - I hear water drippingin this room!\nYou - The Fountain must be here!");
		else
		{
			Game.PrintText(isActivated ? "Him - I hear the echoe of the Fountain of Objects." : "Him - I hear the echoe of  water dripping.\nYou - The fountain is      nearby!");
		}
    }

    public override void Use() 
	{
		Activate();
		Game.PrintText(isActivated ? "Him - I've put the Object  Gem into a hole on the      fountain..." : "Him - Take the Gem out ? Why?"); 
		Game.PrintText(isActivated ? "Him - Wow! The water is    flowing ! Now I'm wet..." : "Him - Okay, it's done...   I'm still wet..."); 
	}

    private void Activate() => isActivated = ! isActivated;

    public override Point GetCardRepresentation() => !isActivated ? Game.FountainOff : frame1 ? Game.FountainOn1 : Game.FountainOn2 ;
}
