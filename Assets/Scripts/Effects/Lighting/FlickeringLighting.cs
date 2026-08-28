using System;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using Random = UnityEngine.Random;

public class FlickeringLighting : Effect
{
    DirectionalLight directionalLight;
    Light light;
    
    float baseIntensity;
    void Start()
    {
        light = GetComponent<Light>();
        baseIntensity = light.intensity;
    }
    public override void SyncedUpdate()
    {
        light.intensity = baseIntensity * Random.Range(0.85f, 2.15f);
    }
}