public class Tile
{
	public bool IsBottomTile { get; private set; }
	public int X { get; private set; }
	public int Y { get; private set; }

	public IEntity Entity;

	public void Initialize( int x, int y)
	{
		X = x;
		Y = y;
		IsBottomTile = y == 0;
	}

	public void BindEntity(IEntity tileEntity)
	{
		Entity = tileEntity;
	}
}

