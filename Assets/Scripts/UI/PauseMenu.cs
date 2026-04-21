using System;
using UnityEngine;
using UnityEngine.UI;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button Resume;
    [SerializeField] private Button Quit;

    private void Awake()
    {
        Resume.onClick.AddListener(UIManager.Instance.ChangeMenu);
        Quit.onClick.AddListener(UIManager.Instance.QuitGame);
    }
    
}
