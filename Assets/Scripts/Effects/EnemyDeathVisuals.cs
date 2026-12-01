using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class EnemyDeathVisuals : MonoBehaviour
{
    private static readonly int Dissolve = Shader.PropertyToID("_Dissolve");
    private static Shader dissolveShader;
    private static GameObject smokePrefab;

    private readonly Dictionary<Material, Material> dissolveMaterials = new();

    internal void Begin(float delay, float duration)
    {
        StartCoroutine(DissolveAndSmoke(delay, duration));
    }

    private IEnumerator DissolveAndSmoke(float delay, float duration)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (dissolveShader == null)
            dissolveShader = Resources.Load<Shader>("EnemyDeathDissolve");
        if (smokePrefab == null)
            smokePrefab = Resources.Load<GameObject>("EnemyDeathSmoke");

        Bounds bounds = new Bounds(transform.position, Vector3.zero);
        bool foundMesh = false;
        foreach (var renderer in GetComponentsInChildren<Renderer>())
        {
            if (!renderer.enabled || (renderer is not SkinnedMeshRenderer && renderer is not MeshRenderer))
                continue;

            if (foundMesh)
                bounds.Encapsulate(renderer.bounds);
            else
                bounds = renderer.bounds;
            foundMesh = true;

            if (dissolveShader == null)
                continue;

            var materials = renderer.sharedMaterials;
            for (int index = 0; index < materials.Length; index++)
            {
                if (materials[index] != null)
                    materials[index] = GetDissolveMaterial(materials[index]);
            }
            renderer.sharedMaterials = materials;
        }

        if (smokePrefab != null)
        {
            var smoke = Instantiate(smokePrefab, bounds.center, Quaternion.identity);
            float scale = Mathf.Clamp(bounds.size.magnitude * 0.42f, 0.45f, 1.2f);
            smoke.transform.localScale = Vector3.one * scale;
        }

        float startTime = Time.time;
        float progress;
        do
        {
            progress = Mathf.Clamp01((Time.time - startTime) / duration);
            foreach (var material in dissolveMaterials.Values)
                material.SetFloat(Dissolve, Mathf.Lerp(-0.01f, 1.01f, progress));
            if (progress < 1f)
                yield return null;
        } while (progress < 1f);
    }

    private Material GetDissolveMaterial(Material source)
    {
        if (dissolveMaterials.TryGetValue(source, out var material))
            return material;

        material = new Material(dissolveShader);
        string mapProperty = source.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";
        if (source.HasProperty(mapProperty))
        {
            material.SetTexture("_BaseMap", source.GetTexture(mapProperty));
            material.SetTextureScale("_BaseMap", source.GetTextureScale(mapProperty));
            material.SetTextureOffset("_BaseMap", source.GetTextureOffset(mapProperty));
        }

        string colorProperty = source.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
        if (source.HasProperty(colorProperty))
            material.SetColor("_BaseColor", source.GetColor(colorProperty));

        dissolveMaterials.Add(source, material);
        return material;
    }

    private void OnDestroy()
    {
        foreach (var material in dissolveMaterials.Values)
            Destroy(material);
    }
}
