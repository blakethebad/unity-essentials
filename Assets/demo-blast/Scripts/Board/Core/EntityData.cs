public enum EntityType
{
	None = 0,
	Stone = 1,
	Collectible = 2,
}

public struct EntityData
{
	public EntityType entityType;
	public StoneColor stoneColor;
}
