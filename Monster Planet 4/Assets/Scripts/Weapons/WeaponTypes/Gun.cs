using UnityEngine;

public interface Gun : WeaponType
{
    public abstract int magazineSize { get; }
    public abstract void Reload(int ammo);
}
