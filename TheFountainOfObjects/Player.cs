
using ConsoleImage;
using TheFountainOfObjects;

internal class Player 
{
	// PROPERTIES & FIELDS
	public int X { get; private set;} = 0;
	public int Y { get; private set;} = 0;
	
	public Game Game { get; private set; }

	// CONSTRUCTORS

	public Player(int x, int y) => (X, Y) = (x, y);

	// METHODS
	public void Sense(Grid<IRoom> gameGrid) 
	{
        gameGrid.GetGrid[X][Y].GetFeedback(true);
		for (int y = Y-1; y <= Y + 1; y++)
		{
			for (int x = X-1; x <= X+1; x++)
			{
				if (!(x == X && y == Y))
					try 
					{
						gameGrid.GetGrid[x][y].GetFeedback(false);
                    }
					catch  (IndexOutOfRangeException) { }
			}
        }
	}
	
	public Actions GetActionToPerform() 
	{
		Actions actionToPerform = Actions.Unassigned;
		Game.PrintText("Him - What should I do ? ", false);
		while (actionToPerform == Actions.Unassigned) 
		{
            ConsoleKey responce = Console.ReadKey().Key;
            switch (responce)
            {
				case ConsoleKey.Spacebar:
                    actionToPerform = Actions.Activate; break;
                case ConsoleKey.UpArrow:
                    actionToPerform = Actions.North; break;
                case ConsoleKey.DownArrow:
					actionToPerform = Actions.South; break;
				case ConsoleKey.LeftArrow:
                    actionToPerform = Actions.West; break;
                case ConsoleKey.RightArrow:
					actionToPerform = Actions.East; break;
				case ConsoleKey.Escape:
					actionToPerform = Actions.Quit; break;
                default:
                    Game.PrintText("Him - Sorry, What did you  mean ?", false);
					break;
            }
        }
		return actionToPerform;
	}
	
	public void PerformAction(Actions action, Grid<IRoom> world, Game game)
	{
		var lastPos = new Point(X, Y);
		
		switch (action)
		{
			case Actions.North:
				Game.PrintText("You Should go North.");
				if (!world.IsInRange(X - 1, Y))
				{
					Game.PrintText("Him - Ouch! I can't go     further that way...");
				}
				else X -= 1;
				break;
            case Actions.South:
				Game.PrintText("You Should go South.");
                if (!world.IsInRange(X + 1, Y))
                {
	                Game.PrintText("Him - Ouch! I can't go     further that way...");
                }
                else X += 1;
                break;
            case Actions.East:
				Game.PrintText("You Should go East.");
                if (!world.IsInRange(X, Y + 1))
                {
	                Game.PrintText("Him - Ouch! I can't go     further that way...");
                }
                else Y += 1;
                break;
            case Actions.West:
				Game.PrintText("You Should go West.");
                if (!world.IsInRange(X, Y - 1))
                {
	                Game.PrintText("Him - Ouch! I can't go     further that way...");
                }
                else Y -= 1;
                break;
			case Actions.Activate:
				Game.PrintText("Try to use something...");
				world.GetGrid[X][Y].Use();
				break;
        }
		
		game.ClearPlayerOutlay(lastPos);
	}
}

// ENUMERATORS
enum Actions { North, South, East, West, Activate, Quit, Unassigned }
