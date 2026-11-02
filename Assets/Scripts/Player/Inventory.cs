using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public Weapon ActiveWeapon; 
    public Consumable ActiveConsumable;
    public LightSourceItem ActiveLightSource;
    [SerializeField] List<Weapon> _weapons;
    [SerializeField] List<Consumable> _consumable = new();
    [SerializeField] List<LightSourceItem> _lightSourceItem = new();
    [SerializeField] public AmmoUI ammoUI;
    [SerializeField] private ConsumableUI consumableUI;

    [SerializeField] private Transform _hand;
    [SerializeField] private Transform _lightHand;
    [SerializeField] private Transform _lookPoint;
    
    [SerializeField] private float holdTime = 0.5f;

    private float pressTime;
    private bool isPressed;
    
    public Player _player;
    private void Start()
    {
        if (consumableUI == null && ammoUI != null)
        {
            var canvas = ammoUI.GetComponentInParent<Canvas>();
            if (canvas != null)
                consumableUI = canvas.GetComponentInChildren<ConsumableUI>(true);
        }
        RefreshConsumableUI();
    }

    private void RefreshConsumableUI()
    {
        if (consumableUI != null)
            consumableUI.ChangeActiveConsumable(ActiveConsumable, CountConsumables(ActiveConsumable));
    }

    public int CountConsumables(Consumable item)
    {
        if (item == null)
            return 0;

        int count = 0;
        foreach (var consumable in _consumable)
        {
            if (consumable != null && consumable.GetType() == item.GetType())
                count++;
        }
        return count;
    }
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
        if (item == null || item.IsStored || _consumable.Contains(item))
            return;

        _consumable.Add(item);
        item.StoreIn(this);
        ActiveConsumable = item;
        if (StatsManager.Instance != null)
            StatsManager.Instance.consumablesPickedUp++;
        RefreshConsumableUI();
    }

    public void AddItem(LightSourceItem item)
    {
        if (item == null || _lightSourceItem.Contains(item))
            return;

        if (ActiveLightSource != null)
            ActiveLightSource.gameObject.SetActive(false);

        _lightSourceItem.Add(item);
        ActiveLightSource = item;
        item.DisableInteractText();

        Transform hand = _lightHand != null ? _lightHand : _hand;
        if (hand == null)
            hand = transform;

        item.transform.SetParent(hand, false);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;

        if (item is HandheldLightSource handheldLight)
            handheldLight.Equip();

        item.gameObject.SetActive(true);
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
        SetItem(_consumable.IndexOf(ActiveConsumable) + 1);
    }

    public void LastItem()
    {
        SetItem(_consumable.IndexOf(ActiveConsumable) - 1);
    }

    public void SetItem(int i)
    {
        if (_consumable.Count == 0 || Time.timeScale <= 0f)
            return;

        ActiveConsumable = _consumable[(i % _consumable.Count + _consumable.Count) % _consumable.Count];
        RefreshConsumableUI();
    }

    public void RemoveItem(Consumable item)
    {
        int index = _consumable.IndexOf(item);
        if (index < 0)
            return;

        _consumable.RemoveAt(index);
        if (ActiveConsumable == item)
            ActiveConsumable = _consumable.Count > 0 ? _consumable[index % _consumable.Count] : null;
        RefreshConsumableUI();
    }

    void UpdateActiveLight()
    {
        if (ActiveLightSource != null && Time.timeScale > 0f)
            ActiveLightSource.FlipLight();
    }

    void UpdateClosestLight()
    {
        print("held");
    }
    
    public void InteractPressed()
    {
        if (Time.timeScale <= 0f)
            return;

        pressTime = Time.time;
        isPressed = true;
    }
    
    public void InteractReleased()
    {
        if (!isPressed)
            return;

        isPressed = false;
        if (Time.timeScale <= 0f)
            return;

        float duration = Time.time - pressTime;

        if (duration >= holdTime)
            UpdateClosestLight();
        else
            UpdateActiveLight();

        isPressed = false;
    }
}
