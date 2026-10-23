using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEssentials.Utilities;

public class StoneViewMono : MonoBehaviour, ITileEntityView
{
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
	[SerializeField] private float dropDuration = 0.3f;
	[SerializeField] private Ease dropEase = Ease.Linear;
	private Stone _stoneEntity;

	private Tween _dropAnimation;

	//Probably the casting here should not supposed to happen but lets see
	public void Bind(ITileEntity tileEntity)
	{
		_stoneEntity = (Stone) tileEntity;
		var color = StoneColors.GetValueOrDefault(_stoneEntity.Color);
		spriteRenderer.color = color;
	}

    public Tween MoveToTile(Tile tile)
    {
		var position = new Vector2(tile.X, tile.Y);

		if(_dropAnimation.isAlive)
			_dropAnimation.Stop();

		_dropAnimation = Tween.Position(transform, position, dropDuration, dropEase);

		return _dropAnimation;
	}

    public void SetEntityPosition(int x, int y)
    {
		var position = new Vector2(x, y);
		transform.position = position;
	}
}


