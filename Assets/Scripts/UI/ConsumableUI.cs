using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConsumableUI : MonoBehaviour
{
    [SerializeField] private Image healingIcon;
    [SerializeField] private ConsumableCubeIcon grenadeIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI count;

    private void Awake()
    {
        ChangeActiveConsumable(null, 0);
    }

    public void ChangeActiveConsumable(Consumable item, int amount)
    {
        bool isGrenade = item is HolyGrenade;
        healingIcon.gameObject.SetActive(item != null && !isGrenade);
        grenadeIcon.gameObject.SetActive(isGrenade);
        itemName.text = item == null ? "NO CONSUMABLES" : isGrenade ? "HOLY GRENADE" : "HEALING";
        count.text = "x" + amount;
    }
}
