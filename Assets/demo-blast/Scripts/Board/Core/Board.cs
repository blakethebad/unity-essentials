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
	private IBoardListener _listener;

	private HashSet<Tile> _damagableTiles;
	private EntitySpawner _entitySpawner;

	private bool _isOnRefillProcess;

	public Board(EntityFactory tileEntityFactory, IBoardListener listener)
	{
		_listener = listener;

		_damagableTiles = new HashSet<Tile>();
		_entitySpawner = new EntitySpawner(tileEntityFactory);
	}

	public void GenerateBoard(int sizeX, int sizeY)
	{
		_tiles = new Tile[sizeX, sizeY];
		_tilesOrdered = new Tile[sizeX * sizeY];
		_entities = new List<IEntity>();

		//TODO: Temporary until level data drives collectible placement

		var orderedIndex = 0;
		for(var y = 0; y < sizeY; y++)
			for(var x = 0; x < sizeX; x++)
			{
				var tile = SetupTile(x,y);
				_tilesOrdered[orderedIndex] = tile;
				orderedIndex++;
			}

		_listener.OnBoardGenerated(in _tilesOrdered);
	}


	private Tile SetupTile(int x, int y)
	{
		var tile = new Tile();
		tile.Initialize(x, y);
		_tiles[x, y] = tile;

		var tileEntity = _entitySpawner.SpawnEntity(tile, out var entityData);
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
		_damagableTiles.Clear();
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

		if(checkedTile.Entity is IDamagable)
			_damagableTiles.Add(checkedTile);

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

		var damagedEntities = new List<IEntity>();
		foreach(var tile in _damagableTiles)
		{
			var entity = tile.Entity;
			var damagable = (IDamagable) entity;
			damagable.TakeDamage();
			damagedEntities.Add(entity);

			if(damagable.IsAlive)
				continue;

			tile.Entity = null;
			_entities.Remove(entity);
		}

		_listener.OnEntitiesDamaged(damagedEntities);
		_listener.OnEntitiesMatched(matchedEntities, StartRefillProcess);
	}

	private void StartRefillProcess()
	{
		if(_isOnRefillProcess)
			return;

		DropEntities();
	}

	private void DropEntities()
	{
		var emptyTiles = new List<Tile>();
		_isOnRefillProcess = true;

		for(var i = 0; i < _tilesOrdered.Length; i++)
		{
			var tile = _tilesOrdered[i];
			if (tile.Entity == null)
				emptyTiles.Add(tile);
		}

		if(emptyTiles.Count <= 0)
		{
			_isOnRefillProcess = false;
			return;
		}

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
			var tileEntity = _entitySpawner.SpawnEntity(emptyTile, out var entityData);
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
