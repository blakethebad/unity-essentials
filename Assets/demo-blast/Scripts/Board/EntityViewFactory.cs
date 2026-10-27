using UnityEngine;

public class EntityViewFactory
{
	private Transform _entityParent;
	private StoneViewMono _stoneViewPrefab;
	private CollectibleViewMono _collectibleViewPrefab;

	public EntityViewFactory(StoneViewMono stoneViewPrefab, CollectibleViewMono collectibleViewPrefab)
	{
		_stoneViewPrefab = stoneViewPrefab;
		_collectibleViewPrefab = collectibleViewPrefab;
	}

	public EntityViewMono CreateView(in EntityData entityData)
	{
		GameObject a = entityData.entityType switch
		{
			EntityType.Stone => Object.Instantiate<StoneViewMono>(_stoneViewPrefab, _entityParent).gameObject,
			EntityType.Collectible => Object.Instantiate<CollectibleViewMono>(_collectibleViewPrefab, _entityParent).gameObject,
			_ => null,
		};

		var view = a.GetComponent<EntityViewMono>();
		return view;
	}

	public void ReleaseView(EntityViewMono tileEntityView)
	{
		var gameObject = tileEntityView.gameObject;
		Object.Destroy(gameObject);
	}
}
