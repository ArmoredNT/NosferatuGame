using TMPro;
using UnityEngine;

public abstract class Interactables : MonoBehaviour, IInteractables
{
    TextMeshProUGUI interactText;

    public void Start()
    {
        interactText = GetComponentInChildren<TextMeshProUGUI>();
        interactText.enabled = false;
    }

    public void EnableInteractText()
    {
        interactText.enabled = true;
    }
    
    public void DisableInteractText()
    {
        interactText.enabled = false;
    }

    public abstract void Interact(GameObject origin);

}
