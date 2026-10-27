using PrimeTween;
using UnityEngine;

public class CollectibleViewMono : EntityViewMono, ICollectibleView, IDroppableView
{
	private const int CollectedSortingOrder = 3;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float collectDuration = 0.5f;
    [SerializeField] private float collectScaleMultiplier = 1.5f;
    [SerializeField] private float collectRiseDistance = 1f;

	private Collectible _collectible;

    public override void Bind(IEntity tileEntity)
    {
		_collectible = (Collectible) tileEntity;
    }

    public Tween DropToTile(Tile tile, float duration)
    {
		var position = new Vector2(tile.X, tile.Y);
		return Tween.Position(transform, position, duration, Ease.Linear);
	}


    public Sequence ShowCollect()
    {
		spriteRenderer.sortingOrder = CollectedSortingOrder;
        return Sequence.Create()
            .Group(Tween.Scale(transform, transform.localScale * collectScaleMultiplier, collectDuration, Ease.OutBack))
            .Group(Tween.PositionY(transform, transform.position.y + collectRiseDistance, collectDuration, Ease.OutQuad))
            .Group(Tween.Alpha(spriteRenderer, 0f, collectDuration, Ease.InQuad));
    }
}
