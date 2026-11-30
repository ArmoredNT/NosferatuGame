using UnityEngine;

public static class GunshotAudio
{
    private static AudioClip[] clips;
    private static AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preload()
    {
        clips = Resources.LoadAll<AudioClip>("Audio/Gunshots");
        foreach (var clip in clips)
            clip.LoadAudioData();
    }

    public static void Play()
    {
        if (clips == null)
            clips = Resources.LoadAll<AudioClip>("Audio/Gunshots");
        if (clips.Length == 0)
            return;

        if (source == null)
        {
            var obj = new GameObject("Gunshot Audio");
            source = obj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
    }
}
