using System.Collections.Generic;
using UnityEngine;

public class EffectManager : Singleton<EffectManager>
{
    [SerializeField] List<Effect> effects = new();
    private float nextEffectUpdate;

    private void Start()
    {
        foreach (var effect in FindObjectsByType<Effect>(FindObjectsSortMode.None))
            AddEffect(effect);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || Time.time < nextEffectUpdate)
            return;
        nextEffectUpdate = Time.time + 0.1f;
        for (int i = effects.Count - 1; i >= 0; i--)
        {
            if (effects[i] == null)
                effects.RemoveAt(i);
            else
                effects[i].SyncedUpdate();
        }
    }

    public void AddEffect(Effect effect)
    {
        if (effect != null && !effects.Contains(effect))
            effects.Add(effect);
    }

    public void RemoveEffect(Effect effect)
    {
        effects.Remove(effect);
    }
}
