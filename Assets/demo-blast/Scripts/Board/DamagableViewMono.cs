using PrimeTween;
using UnityEngine;

public class DamagableViewMono : EntityViewMono, IDroppableView, IDamagableView
{
	private const int DamagedSortingOrder = 3;

	[SerializeField] private SpriteRenderer spriteRenderer;
	private DamagableEntity _damagableEntity;

    public override void Bind(IEntity tileEntity)
    {
		_damagableEntity = (DamagableEntity) tileEntity;
    }

	//TODO: Writing this started getting tiresome. Lets write up a struct to handle this.
    public Tween DropToTile(Tile tile, float duration)
    {
		var position = new Vector2(tile.X, tile.Y);
		return Tween.Position(transform, position, duration, Ease.Linear);
	}

    public Tween ShowDamageTaken()
    {
		spriteRenderer.sortingOrder = DamagedSortingOrder;
		return Tween.PunchScale(transform, new Vector3(0.2f, 0.2f, 0), 0.25f, frequency: 2);
	}
}
