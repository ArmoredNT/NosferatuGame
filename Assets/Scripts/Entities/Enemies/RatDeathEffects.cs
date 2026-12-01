using UnityEngine;

public sealed class RatDeathEffects : MonoBehaviour
{
    private Rat rat;

    internal void Initialize(Rat owner)
    {
        rat = owner;
    }

    public void ReleaseDeathMist()
    {
        rat.ReleaseDeathMist();
    }
}
