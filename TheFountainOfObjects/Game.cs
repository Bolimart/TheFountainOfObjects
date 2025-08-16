using Image = ConsoleImage.ConsoleImage;
using Point = ConsoleImage.Point;

namespace TheFountainOfObjects;

/// The game's class
internal class Game 
{
	// PROPERTIES
	public Grid<IRoom> World { get; private set; }
	public Grid<Point> Map { get; private set; }
	private Player _player;
	RoomFountain _fountain; RoomEntrance _entrance;
    
	#region —— Load Sprites ——
	
	private static Image _hint = new Image(Path.Combine(AppContext.BaseDirectory, "sprites", "HelpScroll.png"));
	private static Image _dialogBox = new Image(Path.Combine(AppContext.BaseDirectory, "sprites", "DialogBox.png"));
	private static Image _charSprites = new Image(Path.Combine(AppContext.BaseDirectory, "sprites", "CharSprites.png"));
	private static int _charWidth = 12, _charHeight = 21;

	public static Point TextPosition;
	
	private Image _spriteSheet = new (Path.Combine(AppContext.BaseDirectory, "sprites", "TileFountainOfObjects.png"));
	private int _tileSize = 32;
	
	public static readonly Point LeftUpperCorner  = new (0, 0);
	public static readonly Point RightUpperCorner = new (32, 0);
	public static readonly Point LeftLowerCorner  = new (0, 32);
	public static readonly Point RightLowerCorner = new (32, 32);
	public static readonly Point UpEntrance       = new (64, 32);
	public static readonly Point DownEntrance     = new (64, 0);
	public static readonly Point LeftEntrance     = new (96, 0);
	public static readonly Point RightEntrance    = new (96, 32);
	public static readonly Point LeftSide         = new (128, 0);
	public static readonly Point RightSide        = new (128, 64);
	public static readonly Point UpSide           = new (128, 96);
	public static readonly Point DownSide         = new (128, 32);
	public static readonly Point EntranceTile     = new (64, 96);
	public static readonly Point FountainOff      = new (64, 64);
	public static readonly Point FountainOn1      = new (32, 64);
	public static readonly Point FountainOn2      = new (32, 96);
	public static readonly Point PlayerOutlay     = new (0, 96);
	public static readonly Point PitTile          = new (0, 64);
	public static readonly Point EmptyTile        = new (96, 96);
	public static readonly Point UnknownTile       = new (96, 64);
	
	#endregion

	// CONSTRUCTOR
	public Game() 
	{
		int worldSize = 0;
		int difficulty = 0;

		#region 1. Ask the Map Size 
		
		Console.WriteLine("Select the size of the map : \n	A : Small \n	B : Medium \n	C : Large");
		do
		{
			switch (Console.ReadKey().KeyChar)
			{
				case 'a':
					worldSize = 4;
					break;
				case 'b':
					worldSize = 5;
					break;
				case 'c':
					worldSize = 6;
					break;
				default:
					Console.WriteLine("The request was not understood, can you try again ?");
					break;
			}
		} while (worldSize == 0);

		#endregion
		
		#region 2. Ask the Difficulty 
		
		Console.Clear();
		Console.WriteLine("Select the difficulty of the game : \n	A : Normal \n	B : Hard");
		do
		{
			switch (Console.ReadKey().KeyChar)
			{
				case 'a':
					difficulty = 1;
					break;
				case 'b':
					difficulty = 2;
					break;
				default:
					Console.WriteLine("The request was not understood, can you try again ?");
					break;
			}
		} while (difficulty == 0);
        
		#endregion

		GenerateWorld(worldSize, difficulty);
		Console.Clear();
	}
	
	// METHODS
	
	/// <summary>
	/// Use to start the game
	/// </summary>
	public void StartGame()
	{
		Console.WriteLine(
			"     Today is the day! The One and only True Programer the world! And you will be the one who will guide him through the maze that's The fountain of object!\nBut you will have to be carefull, no light can enter this cave, and it is now full of trap since the Uncoded One came. So you will have to comunicate with The True Programmer to help him pass through this Maze \nFind the Fountain of Objects, activate it, and make him return safely to the entrance.\nLook out for pits. He will feel a breeze if a pit is in an adjacent room. If he fall into a pit, he will die.\n\n\t\e[1;31m Before continuing, use Ctrl+MMB to scroll out to the maximum and put the Console on Fullscreen \e[0m\n\n\t\t\e[5m [Press any key to start] \e[0m");
		Console.ReadKey();
		Console.Clear();
		DateTime beginTime = DateTime.UtcNow;

		Actions action;
		RevealCard();
		Display(true);
		while (!IsGameFinished())
		{
			RevealCard();
			Display();
			_player.Sense(World);
			action = _player.GetActionToPerform();
			if (action == Actions.Quit)
				break;
			_player.PerformAction(action, World, this);
		}
		RevealCard();
		Display();
		_player.Sense(World);
		PrintText(IsGameFinished() ? "You have failed...\nAll hope is gone... " : "The Fountain of Objects has been reactivated, and everyone's safe! \nYou win!");
		DateTime finishTime = DateTime.UtcNow;
		TimeSpan time = finishTime - beginTime;
		PrintText($"You spent {Convert.ToInt32(time.TotalMinutes)} minutes and {time.Seconds} seconds in the cave.");
	}

	private (int, int) PlaceRoom(int size, IRoom room)
	{
		var roomPosition = new Random();

		(int X, int Y) roomCoord;

		do
		{
			roomCoord = (roomPosition.Next(size), roomPosition.Next(size));

		} while (World.GetGrid[roomCoord.X][roomCoord.Y].ToString() != "RoomEmpty");
		World.GetGrid[roomCoord.X][roomCoord.Y] = room;
		return roomCoord;
	}

	private void GenerateWorld(int size, int difficulty)
	{
		Random roomPosition = new Random();
		int pitNum = size <= 4 ? 1 * difficulty : size <= 5 ? 2 * difficulty : 3 * difficulty;

		// creation if the world's grid
		World = new Grid<IRoom>(size, size);
		World.Fill<RoomEmpty>();

		// Creation of the fountain
		(int X, int Y) fountainCoord = (roomPosition.Next(size), roomPosition.Next(size));
		_fountain = new RoomFountain();
		World.GetGrid[fountainCoord.X][fountainCoord.Y] = _fountain;

		// creation of the entrance
		_entrance = new RoomEntrance();
		(int X, int Y) entranceCoord = PlaceRoom(size, _entrance);

		// creation of the pits
		for (int i = 0; i < pitNum; i++)
			PlaceRoom(size, new RoomPit());

		// Place the player at the entrance
		_player = new Player(entranceCoord.X, entranceCoord.Y);

		// Fill the player's Map
		Map = new Grid<Point>(size, size);
		Map.Fill(UnknownTile);
		
		TextPosition = new Point(_tileSize * Map.GetGrid.Length * 6 + 20, _tileSize * Map.GetGrid.Length * 3 - 128);
	}

	private void RevealCard()
	{
		Map.GetGrid[_player.X][_player.Y] = World.GetGrid[_player.X][_player.Y].GetCardRepresentation();
	}

	private void Display(bool all = false)
	{
		
		void DrawUpperRow(int y, int x)
		{
			y *= _tileSize;
			for (int i = 0; i < World.GetGrid.Length; i++)
			{
				_spriteSheet.Print(new Point(x, y), LeftUpperCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), UpEntrance, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), RightUpperCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
			}
		}

		void DrawLowerRow(int y, int x)
		{
			y *= _tileSize;
			for (int i = 0; i < World.GetGrid.Length; i++)
			{
				_spriteSheet.Print(new Point(x, y), LeftLowerCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), DownEntrance, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), RightLowerCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
			}
		}

		void DrawMiddleRow(int x, int y, int row)
		{
			y *= _tileSize;
			_spriteSheet.Print(new Point(x, y), LeftSide, (_tileSize, _tileSize));
			x += _tileSize * 2;
			_spriteSheet.Print(new Point(x, y), Map.GetGrid[row][0], (_tileSize, _tileSize));
			x += _tileSize * 2;
			_spriteSheet.Print(new Point(x, y), LeftEntrance, (_tileSize, _tileSize));
			
			for (int i = 1; i < World.GetGrid.Length - 1; i++)
			{
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), RightEntrance, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), Map.GetGrid[row][i], (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), LeftEntrance, (_tileSize, _tileSize));
			}
			
			x += _tileSize * 2;
			_spriteSheet.Print(new Point(x, y), RightEntrance, (_tileSize, _tileSize));
			x += _tileSize * 2;
			_spriteSheet.Print(new Point(x, y), Map.GetGrid[row][World.GetGrid.Length - 1], (_tileSize, _tileSize));
			x += _tileSize * 2;
			_spriteSheet.Print(new Point(x, y), RightSide, (_tileSize, _tileSize));
		}
		
		if (all)
		{
			// —— Draw All the Map at once

			int x = 0, y = 0, row = 0;
			
			#region 1. Draw the upper Map
			
			for (int i = 0; i < World.GetGrid.Length; i++)
			{
				_spriteSheet.Print(new Point(x, y), LeftUpperCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), UpSide, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y), RightUpperCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
			}
			
			x = 0; y++;
			DrawMiddleRow(x, y, row); row++;
			y++;
			DrawLowerRow(y, x);
			
			#endregion
			
			#region 2. Draw the middle Map
			
			for (int j = 0; j < World.GetGrid.Length - 2; j++)
			{
					y++;
					DrawUpperRow(y, x);
					y++;
					DrawMiddleRow(x, y, row); row++;
					y++;
					DrawLowerRow(y, x);
			}
			
			#endregion
			
			#region 3. Draw the Lower Map
			
			y++;
			DrawUpperRow(y, x);
			y++;
			DrawMiddleRow(x, y, row);
			y++;
			
			for (int i = 0; i < World.GetGrid.Length; i++)
			{
				_spriteSheet.Print(new Point(x, y * 32), LeftLowerCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y * 32), DownSide, (_tileSize, _tileSize));
				x += _tileSize * 2;
				_spriteSheet.Print(new Point(x, y * 32), RightLowerCorner, (_tileSize, _tileSize));
				x += _tileSize * 2;
			}
			
			#endregion
			
			_hint.Print(new Point(_tileSize * Map.GetGrid.Length * 6 + 20, 20));
		}
		
		var playerPos = new Point(_player.Y * _tileSize * 6 + _tileSize * 2, _player.X * _tileSize * 3 + _tileSize);
		_spriteSheet.Print(playerPos, Map.GetGrid[_player.X][_player.Y], (_tileSize, _tileSize));
		_spriteSheet.Print(playerPos, PlayerOutlay, (_tileSize, _tileSize));
	}

	public void ClearPlayerOutlay(Point lastPos)
	{
		var playerPos = new Point(lastPos.Y * _tileSize * 6 + _tileSize * 2, lastPos.X * _tileSize * 3 + _tileSize);
		_spriteSheet.Print(playerPos, Map.GetGrid[_player.X][_player.Y], (_tileSize, _tileSize));
	}

	public static void PrintText(string text, bool stop = true, int maxX = 324)
	{
		_dialogBox.Print(TextPosition);
		int x = TextPosition.X + 36;
		int y = TextPosition.Y + 18;
		foreach (char c in text)
		{
			if (c == '\n')
			{
				y += _charHeight;
				x = TextPosition.X + 36;
				continue;
			}
			int chara = c - 32;
			_charSprites.Print(new Point(x, y), new Point(chara * _charWidth, 0), (_charWidth, _charHeight));
			
			if (x >= maxX * 2 + TextPosition.X)
			{
				x = TextPosition.X + 36;
				y += _charHeight;
			}
			else
				x += _charWidth * 2;
		}
		
		if (stop)
			Console.ReadKey();
	}
	
	private bool IsGameFinished()
	{
		if (World.GetGrid[_player.X][_player.Y] is RoomPit)
		{
			return true;
		}
		else if (World.GetGrid[_player.X][_player.Y].Equals(_entrance) && _fountain.isActivated) 
		{
			return true;
		}
		return false;
	}
}