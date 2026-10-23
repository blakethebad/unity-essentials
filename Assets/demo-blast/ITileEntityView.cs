using PrimeTween;

public interface ITileEntityView
{
	void Bind(ITileEntity tileEntity);

	public void SetEntityPosition(int x, int y);

	public Tween MoveToTile(Tile tile);
}
