using System;
using UnityEngine;

public abstract class Effect : MonoBehaviour
{
    public abstract void SyncedUpdate();
    
    void OnEnable()
    {
        EffectManager.Instance.AddEffect(this);
    }
    void OnDisable()
    {
        EffectManager.Instance.RemoveEffect(this);
    }
    void OnDestroy()
    {
        EffectManager.Instance.RemoveEffect(this);
    }
}