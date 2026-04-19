using UnityEngine;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private GameObject emptyAmmoParent;
    [SerializeField] private GameObject fullAmmoParent;
    [SerializeField] private GameObject ammoPrefab;
    
    [SerializeField] private float UIGap;
    
    private Texture emptyAmmoTexture;
    private Texture fullAmmoTexture;
    private int maxAmmo;
    int currentAmmo;

    public void ChangeActiveWeapon(Texture emptyAmmo, Texture fullAmmo, int ammo)
    {
        emptyAmmoTexture = emptyAmmo;
        fullAmmoTexture = fullAmmo;
        maxAmmo = ammo;

        for (int i = 0; i < ammo; i++)
        {
            
        }
    }

    public void ReloadAmmo()
    {
        currentAmmo = maxAmmo;
    }

    public void SubtractAmmo(int ammo)
    {
        currentAmmo -= ammo;
    }
}
