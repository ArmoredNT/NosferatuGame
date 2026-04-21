using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UI;

/*
 * This may throw bugs when swapping to something like a shovel that does not have ammo
 * just throw in a check or an infinity sign
 *
 * Also a bug may appear if you swap to a weapon without full ammo where the ammo does not uopdate
 * Let me know 5-second fix just lazy rn
 */
public class AmmoUI : MonoBehaviour
{
    [SerializeField] private GameObject emptyAmmoParent;
    [SerializeField] private GameObject fullAmmoParent;
    [SerializeField] private GameObject ammoPrefab;
    
    [SerializeField] private Image weaponImage;
    
    [SerializeField] private Vector3 UIGap;
    
    private Sprite emptyAmmoTexture;
    private Sprite fullAmmoTexture;
    private int maxAmmo;
    public int currentAmmo;

    private List<Image> ammoImages;
    private List<Image> emptyAmmoImages;
    private Image empty;
    private Image full;
    void Awake()
    {
        ammoImages = new List<Image>();
        emptyAmmoImages = new List<Image>();

        Vector3 uiGapIncrease = new Vector3(0, 0, 0);
        
        for (int i = 0; i < 10; i++)
        {
            
            empty = Instantiate(ammoPrefab, emptyAmmoParent.transform).GetComponent<Image>();
            full = Instantiate(ammoPrefab, fullAmmoParent.transform).GetComponent<Image>();
            
            empty.rectTransform.localPosition += uiGapIncrease;
            full.rectTransform.localPosition += uiGapIncrease;
            
            uiGapIncrease += UIGap;
        
            empty.transform.SetParent(emptyAmmoParent.transform);
            full.transform.SetParent(fullAmmoParent.transform);

            empty.enabled = false;
            full.enabled = false;
            weaponImage.enabled = false;
            
            emptyAmmoImages.Add(empty);
            ammoImages.Add(full);
        }
        
    }
    public void ChangeActiveWeapon(Sprite emptyAmmo, Sprite fullAmmo, Sprite weapon, int ammo)
    { 
        emptyAmmoTexture = emptyAmmo;
        fullAmmoTexture = fullAmmo;
        maxAmmo = ammo;
        currentAmmo = ammo;

        weaponImage.sprite = weapon;
        empty.sprite = emptyAmmo;
        full.sprite = fullAmmo;
        
        weaponImage.enabled = true;

        foreach (var v in ammoImages)
        {
            v.enabled = false;
        }
        foreach (var v in emptyAmmoImages)
        {
            v.enabled = false;
        }
        
        for (int i = 0; i < ammo; i++)
        {
            ammoImages[i].sprite = fullAmmoTexture;
            emptyAmmoImages[i].sprite = emptyAmmoTexture;
            
            ammoImages[i].enabled = true;
            emptyAmmoImages[i].enabled = true;
        }
    }

    public void ReloadAmmo()
    {
        currentAmmo = maxAmmo;

        for (int i = 0; i < maxAmmo; i++)
        {
            emptyAmmoImages[i].enabled = true;
        }
    }

    public void SubtractAmmo(int ammo)
    {
        currentAmmo -= ammo;
        emptyAmmoImages[currentAmmo].enabled = false;
    }
}
