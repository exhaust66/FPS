using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public WeaponHandler[] weapons;
    private int current_weapon_index;

    private void Start()
    {
        current_weapon_index = 0;
        weapons[current_weapon_index].gameObject.SetActive(true);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            TurnOnSelectedWeapon(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TurnOnSelectedWeapon(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            TurnOnSelectedWeapon(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            TurnOnSelectedWeapon(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            TurnOnSelectedWeapon(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            TurnOnSelectedWeapon(5);
        }
    }

    void TurnOnSelectedWeapon(int weapon_index)
    {
        if (current_weapon_index == weapon_index) return;

        weapons[current_weapon_index].gameObject.SetActive(false);

        weapons[weapon_index].gameObject.SetActive(true);

        current_weapon_index = weapon_index;
    }

    public WeaponHandler GetCurrentSelectedWeapon()
    {
        return weapons[current_weapon_index];
    }
}
