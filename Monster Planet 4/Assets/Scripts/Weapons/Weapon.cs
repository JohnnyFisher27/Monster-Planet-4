using UnityEngine;

public class Weapon : MonoBehaviour
{
    private WeaponType weapon;
    void Awake()
    {
        EventBus.Instance.UsedAttack += Attack;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.playerController.weapon = this;
    }

    private void OnDestroy()
    {
        EventBus.Instance.UsedAttack -= Attack;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public WeaponType WhatsMyWeapon()
    {
        return weapon;
    }

    public void SwitchWeapon(WeaponType weapon)
    {
        this.weapon = weapon;
    }

    private void Attack(WeaponType wpn)
    {
        if(weapon.ammoCount > 0)
            wpn.Attack();
    }
}
