using UnityEngine;
using UnityEngine.Rendering;

public static class ConsumableRadiusEffect
{
    public static void Show(Vector3 position, float radius, Material material, float duration)
    {
        if (material == null)
            return;

        var effect = new GameObject("Consumable Radius");
        effect.transform.position = position + Vector3.up * 0.08f;
        var line = effect.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 64;
        line.widthMultiplier = 0.08f;
        line.shadowCastingMode = ShadowCastingMode.Off;
        line.receiveShadows = false;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / line.positionCount;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
        Object.Destroy(effect, duration);
    }
}
