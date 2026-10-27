public interface ICollectible
{
	bool IsCollected { get; }
	bool CanCollect(Tile currentTile);
	void Collect();
}
