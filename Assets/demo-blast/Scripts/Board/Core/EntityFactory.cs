public class EntityFactory
{
	public IEntity Create(in EntityData entityData)
	{
		return entityData.entityType switch
		{
			EntityType.Stone => new Stone(entityData.stoneColor),
			EntityType.Collectible => new Collectible(),
			_ => null,
		};
	}
}
