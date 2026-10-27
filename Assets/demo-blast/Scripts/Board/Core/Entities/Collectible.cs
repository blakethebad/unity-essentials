public class Collectible : IEntity, ICollectible
{
    public bool IsCollected { get; private set; }
	
	public Collectible()
	{
		IsCollected = false;
	}

    public bool CanCollect(Tile currentTile)
    {
		return currentTile.IsBottomTile;
    }

    public void Collect()
    {
		IsCollected = true;
    }
}
