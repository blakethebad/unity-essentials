using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.Analytics;
public interface IBoardListener
{
	void OnBoardGenerated(in Tile[] tiles);
	void OnEntityCreated(int posX, int posY, IEntity entity, EntityData entityData);
	void OnEntitiesMatched(List<IEntity> matchedEntities, Action onViewComplete);
	void OnEntitiesDropped(List<Tile> droppedTiles, Action onViewComplete);
	void OnEntitiesCollected(List<IEntity> collectedEntities, Action onViewComplete);
	void OnEntitiesDamaged(List<IEntity> damagedEntities);
}

public class BoardViewMono : MonoBehaviour, IBoardListener
{
	[SerializeField] private float cellDropDuration = 0.2f;

	private Board _board;
	private ITileView[,] _tileViews;
	private Dictionary<IEntity, EntityViewMono> _entityViewMap;

	private TileViewFactory _tileViewFactory;
	private EntityViewFactory _tileEntityFactory;

	public void SetupView(Board board, TileViewFactory tileViewFactory, EntityViewFactory entityFactory)
	{
		_board = board;
		_tileViewFactory = tileViewFactory;
		_tileEntityFactory = entityFactory;
		_entityViewMap = new Dictionary<IEntity, EntityViewMono>();
	}

	public void OnBoardGenerated(in Tile[] tiles)
	{
		for(int i = 0; i < tiles.Length; i++)
		{
			var tile = tiles[i];
			var tileView = _tileViewFactory.GetTileView();
			tileView.Bind(tile);
			tileView.SetTilePosition(tile.X, tile.Y);
			tileView.SetListener(_board);
		}
	}

	public void OnEntityCreated(int posX, int posY, IEntity entity, EntityData entityData)
	{
		var entityView = _tileEntityFactory.CreateView(in entityData);
		_entityViewMap.Add(entity, entityView);
		entityView.Bind(entity);
		entityView.SetEntityPosition(posX, posY);
	}

	public void OnEntitiesMatched(List<IEntity> matchedEntities, Action onViewComplete)
	{
		var matchSequence = Sequence.Create();
		foreach (var entity in matchedEntities)
		{
			if (_entityViewMap.TryGetValue(entity, out var view) && view is IMatchableView matchableView)
				matchSequence.Group(matchableView.ShowMatched());
		}
		matchSequence.OnComplete(() =>
		{
			foreach (var entity in matchedEntities)
			{
				if (_entityViewMap.TryGetValue(entity, out var view))
				{
					_tileEntityFactory.ReleaseView(view);
					_entityViewMap.Remove(entity);
				}
			}

			onViewComplete.Invoke();
		});
	}

	public void OnEntitiesDropped(List<Tile> droppedTiles, Action onViewComplete)
	{
		var dropSequence = Sequence.Create();
		foreach(var tile in droppedTiles)
		{
			var entity = tile.Entity;
			if(entity == null || !_entityViewMap.TryGetValue(entity, out var view))
				continue;

			if(view is IDroppableView droppableView)
				dropSequence.Group(droppableView.DropToTile(tile, cellDropDuration));
		}

		dropSequence.OnComplete(onViewComplete);
	}

	public void OnEntitiesCollected(List<IEntity> collectedEntities, Action onViewComplete)
	{
		foreach (var entity in collectedEntities)
		{
			if (!_entityViewMap.TryGetValue(entity, out var view) || view is not ICollectibleView collectibleView)
				continue;

			_entityViewMap.Remove(entity);
			collectibleView.ShowCollect().OnComplete(() => _tileEntityFactory.ReleaseView(view));
		}

		onViewComplete.Invoke();
	}

    public void OnEntitiesDamaged(List<IEntity> damagedEntities)
    {
		foreach(var entity in damagedEntities)
		{
			if(!_entityViewMap.TryGetValue(entity, out var view) || view is not IDamagableView damagableView)
				continue;

			var damageTween = damagableView.ShowDamageTaken();
			if(entity is IDamagable { IsAlive: true })
				continue;

			_entityViewMap.Remove(entity);
			damageTween.OnComplete(() => _tileEntityFactory.ReleaseView(view));
		}
    }
}
