using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PoisonMist : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float radius = 2.5f;
    [SerializeField, Min(0.1f)] private float lifetime = 5f;
    [SerializeField, Min(1)] private int poisonDamagePerTick = 2;
    [SerializeField, Min(0.1f)] private float poisonDuration = 4f;
    [SerializeField, Min(0.1f)] private float poisonTickInterval = 1f;
    [SerializeField] private LayerMask playerLayers = 1 << 8;
    [SerializeField] private Material mistMaterial;

    private readonly Collider[] hits = new Collider[16];
    private readonly HashSet<Player> affectedPlayers = new();
    private float expiresAt;
    private float nextScan;

    private void Start()
    {
        expiresAt = Time.time + lifetime;

        var particles = gameObject.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.loop = true;
        main.startLifetime = 1.5f;
        main.startSpeed = 0.15f;
        main.startSize = new ParticleSystem.MinMaxCurve(1f, 2f);
        main.startColor = new Color(0.5f, 0.85f, 0.25f, 0.3f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;
        var emission = particles.emission;
        emission.rateOverTime = 25f;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = radius * 0.7f;
        shape.scale = new Vector3(1f, 0.3f, 1f);
        var color = particles.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) }
        );
        color.color = gradient;
        var renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mistMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        particles.Play();
        particles.Emit(25);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;
        if (Time.time >= expiresAt)
        {
            Destroy(gameObject);
            return;
        }
        if (Time.time < nextScan)
            return;
        nextScan = Time.time + 0.2f;

        affectedPlayers.Clear();
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, hits, playerLayers, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            var player = hits[i].GetComponentInParent<Player>();
            if (player != null && affectedPlayers.Add(player))
                PoisonStatus.Apply(player, poisonDamagePerTick, poisonDuration, poisonTickInterval);
        }
    }
}
