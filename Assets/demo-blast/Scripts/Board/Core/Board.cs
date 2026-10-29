using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEssentials.Utilities;
using Random = UnityEngine.Random;

public class Board : ITileListener
{
	private const int TempCollectibleCount = 5;

	private Tile[,] _tiles;
	private Tile[] _tilesOrdered;

	private List<IEntity> _entities;
	private EntityFactory _tileEntityFactory;
	private IBoardListener _listener;
	private StoneColor[] _tempColors = new StoneColor[] { StoneColor.Red, StoneColor.Blue, StoneColor.Green, StoneColor.Yellow, StoneColor.Purple };

	private List<IDamagable> _damagables = new List<IDamagable>();

	public Board(EntityFactory tileEntityFactory, IBoardListener listener)
	{
		_tileEntityFactory = tileEntityFactory;
		_listener = listener;
	}

	public void GenerateBoard(int sizeX, int sizeY)
	{
		_tiles = new Tile[sizeX, sizeY];
		_tilesOrdered = new Tile[sizeX * sizeY];
		_entities = new List<IEntity>();

		//TODO: Temporary until level data drives collectible placement
		var collectibleIndices = GetRandomCollectibleIndices(sizeX, sizeY);

		var orderedIndex = 0;
		for(var y = 0; y < sizeY; y++)
			for(var x = 0; x < sizeX; x++)
			{
				var tile = SetupTile(x,y, collectibleIndices.Contains(orderedIndex));
				_tilesOrdered[orderedIndex] = tile;
				orderedIndex++;
			}

		_listener.OnBoardGenerated(in _tilesOrdered);
	}

	private HashSet<int> GetRandomCollectibleIndices(int sizeX, int sizeY)
	{
		// The bottom row (ordered indices 0..sizeX-1) is excluded
		var collectibleIndices = new HashSet<int>();
		var count = Math.Min(TempCollectibleCount, sizeX * (sizeY - 1));
		while(collectibleIndices.Count < count)
			collectibleIndices.Add(Random.Range(sizeX, sizeX * sizeY));

		return collectibleIndices;
	}

	private Tile SetupTile(int x, int y, bool isCollectible)
	{
		var tile = new Tile();
		tile.Initialize(x, y);
		_tiles[x, y] = tile;

		var randomColorIndex = Random.Range(0, _tempColors.Length - 1);
		var randomColor = _tempColors[randomColorIndex];
		var entityData = isCollectible
			? new EntityData() { entityType = EntityType.Collectible }
			: new EntityData()
			{
				entityType = EntityType.Stone,
				stoneColor = randomColor
			};

		var tileEntity = _tileEntityFactory.Create(in entityData);
		tile.BindEntity(tileEntity);
		_entities.Add(tileEntity);
		_listener.OnEntityCreated(x, y, tileEntity, entityData);

		return tile;
	}

	public void OnTileInputRequested(int x, int y)
	{
		var inputTile = _tiles[x,y];

		if(inputTile.Entity == null || inputTile.Entity is not Stone stone)
			return;

		var matchedTiles = new List<Tile>();
		var checkedTiles = new List<Tile>();
		CheckColorMatchAroundTile(x, y, stone.Color, matchedTiles, checkedTiles);

		if(matchedTiles.Count < 2)
			return;

		MatchTiles(matchedTiles);
	}

	private void CheckColorMatchAroundTile(int x, int y, StoneColor checkedColor, List<Tile> matchedTiles, List<Tile> chekcedTiles)
    {
		if(x >= _tiles.GetLength(0) || x < 0 || y >= _tiles.GetLength(1) || y < 0)
			return;

		var checkedTile = _tiles[x,y];
        if (chekcedTiles.Contains(checkedTile))
            return;

		if(checkedTile.Entity is IDamagable damagable)
			_damagables.Add(damagable);
		
		if(checkedTile.Entity is not Stone stone || stone.Color != checkedColor)
			return;

        chekcedTiles.Add(checkedTile);
        matchedTiles.Add(checkedTile);

		CheckColorMatchAroundTile(checkedTile.X - 1, checkedTile.Y ,checkedColor, matchedTiles, chekcedTiles);
		CheckColorMatchAroundTile(checkedTile.X + 1, checkedTile.Y ,checkedColor, matchedTiles, chekcedTiles);
		CheckColorMatchAroundTile(checkedTile.X, checkedTile.Y - 1 ,checkedColor, matchedTiles, chekcedTiles);
		CheckColorMatchAroundTile(checkedTile.X, checkedTile.Y + 1 ,checkedColor, matchedTiles, chekcedTiles);
    }

	private void MatchTiles(List<Tile> matchedTiles)
	{
		var matchedEntities = new List<IEntity>();
		foreach(var tile in matchedTiles)
		{
			var entity = tile.Entity;
			tile.Entity = null;
			_entities.Remove(entity);
			matchedEntities.Add(entity);
		}

		foreach(var damagable in _damagables)
			damagable.TakeDamage();

		_listener.OnEntitiesMatched(matchedEntities, DropEntities);
	}

	private void DropEntities()
	{
		var emptyTiles = new List<Tile>();

		for(var i = 0; i < _tilesOrdered.Length; i++)
		{
			var tile = _tilesOrdered[i];
			if (tile.Entity == null)
				emptyTiles.Add(tile);
		}

		if(emptyTiles.Count <= 0)
			return;

		var processedTiles = new List<Tile>();
		var droppedTiles = new List<Tile>();
		foreach(var emptyTile in emptyTiles)
			GetTileFromAbove(emptyTile, processedTiles, droppedTiles);

		_listener.OnEntitiesDropped(droppedTiles, CollectEntities);
	}

	private void CollectEntities()
	{
		var collectedEntities = new List<IEntity>();
		foreach(var tile in _tilesOrdered)
		{
			if(tile.Entity is not ICollectible { IsCollected: true })
				continue;

			collectedEntities.Add(tile.Entity);
			_entities.Remove(tile.Entity);
			tile.Entity = null;
		}

		if(collectedEntities.Count <= 0)
		{
			DropEntities();
			return;
		}

		_listener.OnEntitiesCollected(collectedEntities, DropEntities);
	}

	private void GetTileFromAbove(Tile emptyTile, List<Tile> processedTiles, List<Tile> droppedTiles)
	{
		if(processedTiles.Contains(emptyTile))
			return;

		var x = emptyTile.X;
		var y = emptyTile.Y + 1;
		if (y >= _tiles.GetLength(1) || y < 0)
		{
			var randomColorIndex = Random.Range(0, _tempColors.Length - 1);
			var randomColor = _tempColors[randomColorIndex];
			var entityData = new EntityData()
			{
				entityType = EntityType.Stone,
				stoneColor = randomColor
			};
			var tileEntity = _tileEntityFactory.Create(in entityData);
			emptyTile.BindEntity(tileEntity);
			_listener.OnEntityCreated(x, y, tileEntity, entityData);

			_entities.Add(tileEntity);
			droppedTiles.Add(emptyTile);
		}
		else
		{
			var topTile = _tiles[x, y];
			if (topTile.Entity != null)
			{
				var entity = topTile.Entity;
				topTile.Entity = null;
				emptyTile.Entity = entity;
				droppedTiles.Add(emptyTile);

				if(entity is ICollectible collectible && collectible.CanCollect(emptyTile))
					collectible.Collect();
			}
			
			GetTileFromAbove(topTile, processedTiles, droppedTiles);
		}

		processedTiles.Add(emptyTile);
	}
}
