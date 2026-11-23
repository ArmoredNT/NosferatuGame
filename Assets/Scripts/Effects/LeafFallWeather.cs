using UnityEngine;

public sealed class LeafFallWeather : MonoBehaviour
{
    [SerializeField] private Transform followTarget;
    [SerializeField] private Material leafMaterial;
    [SerializeField] private Texture2D[] leafTextures;
    [SerializeField] private Vector3 emissionSize = new Vector3(34f, 2f, 30f);
    [SerializeField] private Vector3 emissionOffset = new Vector3(0f, 8f, 3f);
    [SerializeField, Min(0f)] private float leavesPerSecond = 26f;
    [SerializeField] private Vector2 leafSize = new Vector2(0.16f, 0.44f);
    [SerializeField] private Vector3 wind = new Vector3(0.7f, -1.2f, 0.25f);

    private Material[] materials;
    private ParticleSystem[] emitters;

    private void Start()
    {
        FollowTarget();
        materials = new Material[leafTextures.Length];
        emitters = new ParticleSystem[leafTextures.Length];

        for (int index = 0; index < leafTextures.Length; index++)
        {
            Texture2D texture = leafTextures[index];
            Material material = new Material(leafMaterial) { mainTexture = texture };
            materials[index] = material;
            emitters[index] = CreateEmitter(texture.name, material);
        }
    }

    private ParticleSystem CreateEmitter(string leafName, Material material)
    {
        GameObject emitter = new GameObject(leafName);
        emitter.SetActive(false);
        emitter.transform.SetParent(transform, false);
        ParticleSystem particles = emitter.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = particles.main;
        main.playOnAwake = false;
        main.loop = true;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 8f);
        main.startSize = new ParticleSystem.MinMaxCurve(leafSize.x, leafSize.y);
        main.startRotation3D = true;
        main.startRotationX = new ParticleSystem.MinMaxCurve(-0.8f, 0.8f);
        main.startRotationY = new ParticleSystem.MinMaxCurve(-1f, 1f);
        main.startRotationZ = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = leavesPerSecond / leafTextures.Length;
        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = emissionSize;
        shape.position = emissionOffset;

        ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = wind.x;
        velocity.y = wind.y;
        velocity.z = wind.z;

        ParticleSystem.NoiseModule noise = particles.noise;
        noise.enabled = true;
        noise.separateAxes = true;
        noise.strengthX = 0.8f;
        noise.strengthY = 0.25f;
        noise.strengthZ = 0.65f;
        noise.frequency = 0.55f;
        noise.scrollSpeed = 0.65f;

        ParticleSystem.RotationOverLifetimeModule rotation = particles.rotationOverLifetime;
        rotation.enabled = true;
        rotation.separateAxes = true;
        rotation.x = new ParticleSystem.MinMaxCurve(-2f, 2f);
        rotation.y = new ParticleSystem.MinMaxCurve(-2.5f, 2.5f);
        rotation.z = new ParticleSystem.MinMaxCurve(-1.3f, 1.3f);

        Gradient opacity = new Gradient();
        opacity.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f),
                new GradientAlphaKey(1f, 0.76f), new GradientAlphaKey(0f, 1f)
            });
        ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
        color.enabled = true;
        color.color = opacity;

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = material;
        emitter.SetActive(true);
        particles.Play();
        return particles;
    }

    private void LateUpdate() => FollowTarget();

    private void FollowTarget()
    {
        if (followTarget != null)
            transform.position = followTarget.position;
    }

    private void OnEnable()
    {
        if (emitters == null)
            return;

        FollowTarget();
        foreach (ParticleSystem emitter in emitters)
            emitter.Play();
    }

    private void OnDisable()
    {
        if (emitters == null)
            return;

        foreach (ParticleSystem emitter in emitters)
            emitter.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void OnDestroy()
    {
        if (materials == null)
            return;

        foreach (Material material in materials)
            Destroy(material);
    }
}
