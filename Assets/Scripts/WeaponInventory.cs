using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponInventory : MonoBehaviour
{
    public GameObject[] weapons;

    private int currentWeaponIndex = 0;

    void Start()
    {
        EquipWeapon(currentWeaponIndex);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.qKey.wasPressedThisFrame)
        {
            NextWeapon();
        }
    }

    void EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length)
            return;

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(false);
        }

        weapons[index].SetActive(true);

        currentWeaponIndex = index;
    }

    void NextWeapon()
    {
        if (weapons.Length == 0)
            return;

        int nextIndex = (currentWeaponIndex + 1) % weapons.Length;

        EquipWeapon(nextIndex);
    }

}