internal class Grid<T> 
{
	// FIELDS
	T[][] grid;
	int maxRangeX, maxRangeY;
	
	// PROPRETIES
	public T[][] GetGrid { get => grid; }
	
	// CONSTRUCTORS
	public Grid(int x, int y) 
	{
		grid = new T[x][];
		for (int i = 0; i < y; i++) grid[i] = new T[y];
		(maxRangeX, maxRangeY) = (x - 1, y - 1);
	}
	
	// METHODS

	/// <summary>
	/// For types in the Heap
	/// </summary>
	/// <typeparam name="O"></typeparam>
	public void Fill <O> () where O : T, new()
	{
        foreach (T[] column in grid)
        {
			for (int i = 0; i < column.Length; i++)
				column[i] = new O();
        }
    }

    /// <summary>
    /// For types in the Stack
    /// </summary>
    /// <param name="obj"></param>
    public void Fill(T obj)
    {
        foreach (T[] column in grid)
        {
            for (int i = 0; i < column.Length; i++)
                column[i] = obj;
        }
    }

    public bool IsInRange(int x, int y) => ! (maxRangeX < x || maxRangeY < y || y < 0 || x < 0);

    public override string ToString()
    {
		string repr = "";
		foreach (T[] column in grid)
        {
            foreach (T obj in column)
				repr += $"[{obj.ToString()}]";
			repr += "\n";
        }

        return repr;
    }
}
