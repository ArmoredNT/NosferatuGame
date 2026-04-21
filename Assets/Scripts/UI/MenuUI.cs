using UnityEngine;

public class MenuUI : MonoBehaviour
{
    void Start()
    {
        UIManager.Instance.SetMenuUI(this);
        gameObject.SetActive(false);
    }

}
