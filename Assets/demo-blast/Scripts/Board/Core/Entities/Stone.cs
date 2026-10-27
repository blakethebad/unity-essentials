public class Stone : IEntity
{
	//TODO: This should be ColorMatchable and check it inside with the color
	public StoneColor Color => _stoneColor;
	private StoneColor _stoneColor;

	public Stone(StoneColor stoneColor)
	{
		_stoneColor = stoneColor;
	}
}
