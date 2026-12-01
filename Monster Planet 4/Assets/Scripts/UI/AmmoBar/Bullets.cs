using UnityEngine;

public class Bullets : MonoBehaviour
{
    [SerializeField] private GameObject[] ammoSlots;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventBus.Instance.UsedAttack += ConsumeAmmo;
    }

    private void OnDestroy()
    {
        EventBus.Instance.UsedAttack -= ConsumeAmmo;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void ConsumeAmmo(WeaponType weapon)
    {
        //if (weapon is Pistol && ammoCount > 0)
    }
}
