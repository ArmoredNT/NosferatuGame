using UnityEngine;

public class LegAnimations : Singleton<LegAnimations>
{
    Animator animator;
    [SerializeField, Range(-1f, 1f)]
    private float xAlignment;
    
    [SerializeField, Range(-1f, 1f)]
    private float yAlignment;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("X", xAlignment);
        animator.SetFloat("Y", yAlignment);
    }
}
