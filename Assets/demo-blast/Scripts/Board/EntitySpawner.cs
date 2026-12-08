using UnityEngine;

public class EntitySpawner
{
	//TODO: These will later be set by the level data and each row by itself. For now we will just have concrete values
	private const float DamagableDropChance = 0.09f;
	private const float CollectibleDropChance = 0.033f;
	private const int DamagableHealth = 1;

	private readonly StoneColor[] _tempColors = new StoneColor[] { StoneColor.Red, StoneColor.Blue, StoneColor.Green, StoneColor.Yellow, StoneColor.Purple };

	private EntityFactory _entityFactory;

	public EntitySpawner(EntityFactory entityFactory)
	{
		_entityFactory = entityFactory;
	}

	public IEntity SpawnEntity(Tile firstTile, out EntityData entityData)
	{
		entityData = GenerateEntityData(firstTile);
		return _entityFactory.Create(in entityData);
	}

	public EntityData GenerateEntityData(Tile firstTile)
	{
		var canSpawnDamagable = Random.value < DamagableDropChance;
		var canSpawnCollectible = Random.value < CollectibleDropChance;

		EntityData entityData = default;

		if(canSpawnDamagable)
		{
			entityData = new EntityData { entityType = EntityType.Damagable, damagableHealth = DamagableHealth };
		}
		else if(canSpawnCollectible && !firstTile.IsBottomTile) //TODO: This is guessing the collection logic is always going to be with bottom tile so its not that good.
		{
			entityData = new EntityData { entityType = EntityType.Collectible };
		}
		else
		{
			var randomColorIndex = Random.Range(0, _tempColors.Length - 1);
			var randomColor = _tempColors[randomColorIndex];
			entityData = new EntityData() { entityType = EntityType.Stone, stoneColor = randomColor };
		}

		return entityData;
	}
}
