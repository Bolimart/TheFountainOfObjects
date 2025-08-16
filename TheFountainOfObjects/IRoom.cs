using ConsoleImage;

internal interface IRoom 
{
	public void GetFeedback(bool isPlayerOn);

	public Point GetCardRepresentation();
	
	public void Use();
}
