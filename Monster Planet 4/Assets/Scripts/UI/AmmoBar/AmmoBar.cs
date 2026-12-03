using System;
using UnityEngine;

public class AmmoBar : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    private GameObject[] ammoLine;
    private int index;

    void Awake()
    {
        EventBus.Instance.WeaponSwitched += CreateWeapons;
        EventBus.Instance.UsedAttack += ConsumeAmmo;
        EventBus.Instance.onReload += Reload;
    }

    void OnDestroy()
    {
        EventBus.Instance.WeaponSwitched -= CreateWeapons;
        EventBus.Instance.UsedAttack -= ConsumeAmmo;
        EventBus.Instance.onReload -= Reload;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CreateWeapons(int ammoCount)
    {
        if (ammoLine != null && ammoLine.Length > 0)
            Array.Clear(ammoLine, 0, ammoLine.Length);

        ammoLine = new GameObject[ammoCount];

        for (int i = 0; i < ammoCount; i++)
        {
            ammoLine[i] = Instantiate(prefab, transform);
            ammoLine[i].transform.localPosition = new Vector3(24*i, 0, 0);
        }
        index = ammoCount - 1;
    }

    private void ConsumeAmmo(WeaponType weapon)
    {
        if (weapon is Pistol && index >= 0)
        {
            ammoLine[index].transform.Find("Pistol-Bullet_0").gameObject.SetActive(false);
            index--;
        }
    }

    private void Reload(int ammo)
    {
        index += ammo;
        for(int i=0; i<ammo; i++)
            ammoLine[i].transform.Find("Pistol-Bullet_0").gameObject.SetActive(true);
    }
}
