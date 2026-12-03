using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Reload(Weapon weapon, int amount)
    {
        Gun gun = weapon.WhatsMyWeapon<Gun>();
        if (gun != null)
        {
            gun.Reload(amount);
            EventBus.Instance.Reloaded(amount);
        }
    }
}
