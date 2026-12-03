using UnityEngine;

/// <summary>Persistent master/music/effects volume shared by the menu and all levels.</summary>
public static class SpaceRunAudioSettings
{
    const string MasterKey = "SpaceRun.MasterVolume";
    const string MusicKey = "SpaceRun.MusicVolume";
    const string EffectsKey = "SpaceRun.EffectsVolume";

    public static float Master => PlayerPrefs.GetFloat(MasterKey, 0.8f);
    public static float Music => PlayerPrefs.GetFloat(MusicKey, 0.7f);
    public static float Effects => PlayerPrefs.GetFloat(EffectsKey, 0.8f);

    public static void SetMaster(float value) => Save(MasterKey, value);
    public static void SetMusic(float value) => Save(MusicKey, value);
    public static void SetEffects(float value) => Save(EffectsKey, value);

    static void Save(string key, float value)
    {
        PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
        PlayerPrefs.Save();
        Apply();
    }

    public static void Apply()
    {
        AudioListener.volume = Master;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(Music);
            AudioManager.Instance.SetSFXVolume(Effects);
        }
    }

    public static void EnsureAudioManager()
    {
        if (AudioManager.Instance == null)
        {
            GameObject go = new GameObject("AudioManager");
            AudioManager manager = go.AddComponent<AudioManager>();
            manager.musicSource = go.AddComponent<AudioSource>();
            manager.sfxSource = go.AddComponent<AudioSource>();
            manager.musicSource.playOnAwake = false;
            manager.sfxSource.playOnAwake = false;
        }
        Apply();

        // One short loop from the team-supplied recording continues across scene loads.
        AudioClip track = Resources.Load<AudioClip>("SpaceAmbient");
        if (track != null) AudioManager.Instance.PlayMusic(track);
    }
}
