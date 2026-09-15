using System.Collections.Generic;
using UnityEngine;

public class EffectManager : Singleton<EffectManager>
{
    [SerializeField] List<Effect> effects = new();
    void Start()
    {
        Time.fixedDeltaTime = 0.1f;
    }

    private void FixedUpdate()
    {
        foreach (var e in effects)
        {
            e.SyncedUpdate();
        }
    }

    public void AddEffect(Effect effect)
    {
        effects.Add(effect);
    }

    public void RemoveEffect(Effect effect)
    {
        effects.Remove(effect);
    }
}