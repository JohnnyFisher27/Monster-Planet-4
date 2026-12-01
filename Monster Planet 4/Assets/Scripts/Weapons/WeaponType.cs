using UnityEngine;

public interface WeaponType
{
    public abstract string name { get; }
    public abstract int damage { get; }
    public abstract int ammoCount { get; }
    public abstract void Attack();
}
