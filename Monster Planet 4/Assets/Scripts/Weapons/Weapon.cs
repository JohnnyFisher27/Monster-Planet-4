using System;
using Unity.VisualScripting;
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

    //solution to my problem https://stackoverflow.com/questions/10718364/check-if-t-inherits-or-implements-a-class-interface
    public T WhatsMyWeapon<T>()
    {
        if (typeof(T).IsAssignableFrom(weapon.GetType()))
            return (T) this.weapon;
        else return default(T);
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
