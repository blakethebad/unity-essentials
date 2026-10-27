using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEssentials.Utilities;

public class StoneViewMono : EntityViewMono, IDroppableView, IMatchableView
{
	private const int DefaultSortingOrder = 1;
	private const int MatchedSortingOrder = 2;
	private static readonly Dictionary<StoneColor, Color> StoneColors = new()
	{
		{ StoneColor.None, Color.clear },
		{ StoneColor.Blue, new Color32(0x2F, 0x80, 0xED, 0xFF) },
		{ StoneColor.Green, new Color32(0x27, 0xAE, 0x60, 0xFF) },
		{ StoneColor.Yellow, new Color32(0xF2, 0xC9, 0x4C, 0xFF) },
		{ StoneColor.Purple, new Color32(0x9B, 0x51, 0xE0, 0xFF) },
		{ StoneColor.Red, new Color32(0xEB, 0x57, 0x57, 0xFF) },
	};

	[SerializeField] private SpriteRenderer spriteRenderer;
	private Stone _stoneEntity;

	//Probably the casting here should not supposed to happen but lets see
	public override void Bind(IEntity tileEntity)
	{
		_stoneEntity = (Stone) tileEntity;
		var color = StoneColors.GetValueOrDefault(_stoneEntity.Color);
		spriteRenderer.color = color;
		spriteRenderer.sortingOrder = DefaultSortingOrder;
	}

    public Tween DropToTile(Tile tile, float duration)
    {
		var position = new Vector2(tile.X, tile.Y);
		return Tween.Position(transform, position, duration, Ease.Linear);
	}

    public Tween ShowMatched()
    {
		spriteRenderer.sortingOrder = MatchedSortingOrder;
		return Tween.PunchScale(transform, new Vector3(0.2f, 0.2f, 0), 0.25f, frequency: 2);
    }
}


