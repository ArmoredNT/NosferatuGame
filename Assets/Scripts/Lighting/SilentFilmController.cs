using UnityEngine;

public class SilentFilmController : MonoBehaviour
{
    [Header("Material")]
    public Material silentFilmMaterial;

    [Header("Color")]
    public Color filmTint = Color.white;

    [Range(0f, 1f)]
    public float tintStrength = 0f;

    [Header("Film Damage")]

    [Range(0f, 0.25f)]
    public float grainIntensity = 0.06f;

    [Tooltip("Larger values create larger grain")]
    [Range(1f, 300f)]
    public float grainSize = 1.5f;

    [Range(0f, 0.5f)]
    public float scratchIntensity = 0.06f;

    [Range(0f, 0.5f)]
    public float dustIntensity = 0.08f;

    [Header("Vignette")]

    [Range(0f, 1f)]
    public float vignetteIntensity = 0.2f;

    [Range(0.5f, 4f)]
    public float vignetteSoftness = 2f;

    [Header("Exposure Flicker")]

    [Range(0f, 0.05f)]
    public float flickerAmount = 0.012f;

    [Range(0f, 0.1f)]
    public float largeFlickerChance = 0.015f;

    [Range(0f, 0.08f)]
    public float largeFlickerAmount = 0.035f;

    [Header("Gate Weave")]

    [Tooltip("Horizontal movement in pixels")]
    public float horizontalWeavePixels = 1f;

    [Tooltip("Vertical movement in pixels")]
    public float verticalWeavePixels = 0.6f;

    [Tooltip("Maximum rotation in degrees")]
    public float rotationAmount = 0.04f;

    [Header("Film Update Rate")]

    [Tooltip("How often the film artifacts change")]
    public float filmFrameRate = 18f;

    private float frameTimer;
    private float frameSeed;

    private float currentFlicker;

    private Vector2 currentGateOffset;
    private float currentGateRotation;

    private static readonly int TintID =
        Shader.PropertyToID("_Tint");

    private static readonly int TintStrengthID =
        Shader.PropertyToID("_TintStrength");

    private static readonly int GrainID =
        Shader.PropertyToID("_GrainIntensity");

    private static readonly int GrainSizeID =
        Shader.PropertyToID("_GrainSize");

    private static readonly int ScratchID =
        Shader.PropertyToID("_ScratchIntensity");

    private static readonly int DustID =
        Shader.PropertyToID("_DustIntensity");

    private static readonly int VignetteID =
        Shader.PropertyToID("_VignetteIntensity");

    private static readonly int VignetteSoftnessID =
        Shader.PropertyToID("_VignetteSoftness");

    private static readonly int FlickerID =
        Shader.PropertyToID("_Flicker");

    private static readonly int FrameSeedID =
        Shader.PropertyToID("_FrameSeed");

    private static readonly int GateOffsetID =
        Shader.PropertyToID("_GateOffset");

    private static readonly int GateRotationID =
        Shader.PropertyToID("_GateRotation");

    private void Start()
    {
        GenerateFilmFrame();
    }

    private void Update()
    {
        if (silentFilmMaterial == null)
            return;

        ApplyBaseProperties();

        frameTimer +=
            Time.unscaledDeltaTime;

        float frameInterval =
            1f /
            Mathf.Max(
                1f,
                filmFrameRate
            );

        if (frameTimer >= frameInterval)
        {
            frameTimer %=
                frameInterval;

            GenerateFilmFrame();
        }

        ApplyAnimatedProperties();
    }

    private void ApplyBaseProperties()
    {
        silentFilmMaterial.SetColor(
            TintID,
            filmTint
        );

        silentFilmMaterial.SetFloat(
            TintStrengthID,
            tintStrength
        );

        silentFilmMaterial.SetFloat(
            GrainID,
            grainIntensity
        );

        silentFilmMaterial.SetFloat(
            GrainSizeID,
            grainSize
        );

        silentFilmMaterial.SetFloat(
            ScratchID,
            scratchIntensity
        );

        silentFilmMaterial.SetFloat(
            DustID,
            dustIntensity
        );

        silentFilmMaterial.SetFloat(
            VignetteID,
            vignetteIntensity
        );

        silentFilmMaterial.SetFloat(
            VignetteSoftnessID,
            vignetteSoftness
        );
    }

    private void GenerateFilmFrame()
    {
        frameSeed++;

        if (frameSeed >= 10000f)
        {
            frameSeed = 0f;
        }

        currentFlicker =
            Random.Range(
                -flickerAmount,
                flickerAmount
            );

        if (
            Random.value <
            largeFlickerChance
        )
        {
            currentFlicker +=
                Random.Range(
                    -largeFlickerAmount,
                    largeFlickerAmount
                );
        }

        float width =
            Mathf.Max(
                Screen.width,
                1
            );

        float height =
            Mathf.Max(
                Screen.height,
                1
            );

        float offsetX =
            Random.Range(
                -horizontalWeavePixels,
                horizontalWeavePixels
            ) / width;

        float offsetY =
            Random.Range(
                -verticalWeavePixels,
                verticalWeavePixels
            ) / height;

        currentGateOffset =
            new Vector2(
                offsetX,
                offsetY
            );

        float rotationDegrees =
            Random.Range(
                -rotationAmount,
                rotationAmount
            );

        currentGateRotation =
            rotationDegrees *
            Mathf.Deg2Rad;
    }

    private void ApplyAnimatedProperties()
    {
        silentFilmMaterial.SetFloat(
            FrameSeedID,
            frameSeed
        );

        silentFilmMaterial.SetFloat(
            FlickerID,
            currentFlicker
        );

        silentFilmMaterial.SetVector(
            GateOffsetID,
            new Vector4(
                currentGateOffset.x,
                currentGateOffset.y,
                0f,
                0f
            )
        );

        silentFilmMaterial.SetFloat(
            GateRotationID,
            currentGateRotation
        );
    }

    private void OnDisable()
    {
        if (silentFilmMaterial == null)
            return;

        silentFilmMaterial.SetFloat(
            FlickerID,
            0f
        );

        silentFilmMaterial.SetVector(
            GateOffsetID,
            Vector4.zero
        );

        silentFilmMaterial.SetFloat(
            GateRotationID,
            0f
        );
    }
}