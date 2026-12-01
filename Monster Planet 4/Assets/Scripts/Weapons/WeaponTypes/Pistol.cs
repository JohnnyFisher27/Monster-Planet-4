using UnityEngine;

public class Pistol : WeaponType
{
    public string name => "Pistol";
    public int damage => 10;
    public int ammoCount {  get; set; }

    public Pistol()
    {
        ammoCount = 6;
    }
    public void Attack()
    {
        ammoCount--;
    }
}
