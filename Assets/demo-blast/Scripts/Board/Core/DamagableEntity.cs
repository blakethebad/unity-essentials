using System;

public class DamagableEntity : IEntity, IDamagable
{
    public bool IsAlive => _health > 0;

	private int _health;

	public DamagableEntity(int initialHealth)
	{
		_health = initialHealth;
	}


    public void TakeDamage()
    {
		_health = Math.Max(0, _health - 1);
    }
}
