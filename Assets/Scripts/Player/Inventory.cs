using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public Weapon ActiveWeapon; 
    public Consumable ActiveConsumable;
    public LightSourceItem ActiveLightSource;
    [SerializeField] List<Weapon> _weapons;
    [SerializeField] List<Consumable> _consumable;
    [SerializeField] List<LightSourceItem> _lightSourceItem;
    [SerializeField] public AmmoUI ammoUI;

    [SerializeField] private Transform _hand;
    [SerializeField] private Transform _lookPoint;
    
    [SerializeField] private float holdTime = 0.5f;

    private float pressTime;
    private bool isPressed;
    
    public Player _player;
    public void AddWeapon(Weapon item)
    {
        if (_weapons.Count > 0) 
            ActiveWeapon.gameObject.SetActive(false);
        _weapons.Add(item);
        ActiveWeapon = item;
        ActiveWeapon.gameObject.SetActive(true);
        ActiveWeapon.SetUIReference(ammoUI);
        ActiveWeapon.Equip();
        ActiveWeapon.transform.position = _hand.transform.position;
        ActiveWeapon.transform.rotation = _hand.transform.rotation;
        ActiveWeapon.transform.SetParent(_hand);
        ActiveWeapon.LookPoint = _lookPoint;
        StatsManager.Instance.weaponsPickedUp += 1;
    }
    
    public void AddItem(Consumable item)
    {
        _consumable.Add(item);
        ActiveConsumable = item;
        ActiveConsumable.gameObject.SetActive(true);
        StatsManager.Instance.consumablesPickedUp += 1;
    }

    public void AddItem(LightSourceItem item)
    {
        _lightSourceItem.Add(item);
        ActiveLightSource = item;
        ActiveConsumable.gameObject.SetActive(true);
    }

    public void UseActiveWeapon()
    {
        if (ActiveWeapon && Time.timeScale > 0f)
            ActiveWeapon.Attack();
    }

    public void ReloadActiveWeapons()
    {
        if (ActiveWeapon && Time.timeScale > 0f)
            ActiveWeapon.ReloadGun();
    }
    
    public void NextWeapon()
    {
        if (ActiveWeapon == null) return;
        ActiveWeapon.gameObject.SetActive(false);
        ActiveWeapon = _weapons[(_weapons.IndexOf(ActiveWeapon) + 1) % _weapons.Count];
        ActiveWeapon.gameObject.SetActive(true);
        ActiveWeapon.Equip();
        
    }

    public void LastWeapons()
    {
        if (ActiveWeapon == null) return;
        ActiveWeapon.gameObject.SetActive(false);
        ActiveWeapon = _weapons[(_weapons.IndexOf(ActiveWeapon) - 1) % _weapons.Count];
        ActiveWeapon.gameObject.SetActive(true);
        ActiveWeapon.Equip();
    }

    public void SetWeapon(int i)
    {
        ActiveWeapon.gameObject.SetActive(false);
        ActiveWeapon = _weapons[i % (_weapons.Count - 1)];
        ActiveWeapon.gameObject.SetActive(true);
        ActiveWeapon.Equip();
    }
    
    public void OnChangeWeapon(InputAction.CallbackContext context)
    {
        float scroll = context.ReadValue<float>();

        if (scroll > 0f)
        {
            NextWeapon();
            ActiveWeapon.Equip();
        }
        else if (scroll < 0f)
        {
            LastWeapons();
            ActiveWeapon.Equip();
        }
    }

    public void RemoveWeapon(Weapon item)
    {
        _weapons.Remove(item);
    }
    
    public void UseActiveItem()
    {
        if (ActiveConsumable == null) return;
        if (ActiveConsumable && Time.timeScale > 0f)
            ActiveConsumable.Activate();
    }
    
    public void NextItem()
    {
        if (ActiveConsumable == null) return;
        ActiveConsumable.gameObject.SetActive(false);
        ActiveConsumable = _consumable[(_consumable.IndexOf(ActiveConsumable) + 1) % _consumable.Count];
        ActiveConsumable.gameObject.SetActive(true);
        
    }

    public void LastItem()
    {
        if (ActiveConsumable == null) return;
        ActiveConsumable.gameObject.SetActive(false);
        ActiveConsumable = _consumable[(_consumable.IndexOf(ActiveConsumable) - 1) % _consumable.Count];
        ActiveConsumable.gameObject.SetActive(true);
    }

    public void SetItem(int i)
    {
        ActiveConsumable.gameObject.SetActive(false);
        ActiveConsumable = _consumable[i % (_consumable.Count - 1)];
        ActiveConsumable.gameObject.SetActive(true);
    }

    public void RemoveItem(Consumable item)
    {
        _consumable.Remove(item);
    }

    void UpdateActiveLight()
    {
        print("tap");
        ActiveLightSource.FlipLight();
    }

    void UpdateClosestLight()
    {
        print("held");
    }
    
    public void InteractPressed()
    {
        pressTime = Time.time;
        isPressed = true;
    }
    
    public void InteractReleased()
    {
        if (!isPressed)
            return;

        float duration = Time.time - pressTime;

        if (duration >= holdTime)
            UpdateClosestLight();
        else
            UpdateActiveLight();

        isPressed = false;
    }
}
