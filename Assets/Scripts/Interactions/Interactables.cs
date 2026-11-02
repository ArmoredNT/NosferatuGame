using TMPro;
using UnityEngine;

public abstract class Interactables : MonoBehaviour, IInteractables
{
    TextMeshProUGUI interactText;

    public virtual void Start()
    {
        interactText = GetComponentInChildren<TextMeshProUGUI>();
        if (interactText != null)
            interactText.enabled = false;
    }

    public void EnableInteractText()
    {
        if (interactText != null)
            interactText.enabled = true;
    }
    
    public void DisableInteractText()
    {
        if (interactText != null)
            interactText.enabled = false;
    }

    public abstract void Interact(GameObject origin);

}
