using PrimeTween;
using UnityEngine;

public abstract class EntityViewMono : MonoBehaviour
{
	public abstract void Bind(IEntity tileEntity);

    public void SetEntityPosition(int x, int y)
    {
		var position = new Vector2(x, y);
		transform.position = position;
	}
}
