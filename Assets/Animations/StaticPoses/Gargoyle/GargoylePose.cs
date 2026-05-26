using UnityEngine;

public class GargoylePose : MonoBehaviour
{
    [SerializeField] int pose;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>(); 
        animator.SetInteger("SetPose", pose);
    }
}
