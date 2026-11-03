using System;
using UnityEngine;

public abstract class Effect : MonoBehaviour
{
    public abstract void SyncedUpdate();
    
    void OnEnable()
    {
        if (EffectManager.Instance != null)
            EffectManager.Instance.AddEffect(this);
    }
    void OnDisable()
    {
        if (EffectManager.Instance != null)
            EffectManager.Instance.RemoveEffect(this);
    }
    void OnDestroy()
    {
        if (EffectManager.Instance != null)
            EffectManager.Instance.RemoveEffect(this);
    }
}
