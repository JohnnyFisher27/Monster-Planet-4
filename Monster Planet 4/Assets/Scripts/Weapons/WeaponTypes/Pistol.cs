using UnityEngine;

public class Pistol : Gun
{
    public string name => "Pistol";
    public int damage => 10;
    public int ammoCount {  get; set; }
    public int magazineSize => 6;

    public Pistol()
    {
        ammoCount = magazineSize;
    }
    public void Attack()
    {
        GameManager.Instance.playerController.Shoot();
        ammoCount--;
    }

    public void Reload(int ammo)
    {
        ammoCount += ammo;
    }
}
