using System.Collections.Generic;
using UnityEngine;

// SAHİBİ: Hamza — bütün sesler ve müzik buradan çalar
// Sahneye eklemeye gerek yok: oyun başlarken kendini yaratır.
// Sesler Resources/Audio, müzik Resources/Music klasöründen adıyla yüklenir.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MusicName = "voxel_revolution";
    private const float MusicVolume = 0.3f;   // müzik efektlerin altında kalsın
    private const float SfxVolume = 0.8f;

    private AudioSource sfxSource;     // ekran sesleri (her yerden aynı duyulur)
    private AudioSource musicSource;   // arka plan müziği
    private Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    // Oyun açılınca, ilk sahne yüklenmeden önce bir kez çalışır
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
        DontDestroyOnLoad(go);   // menü ↔ oyun geçişinde silinmesin, müzik kesilmesin
    }

    void Awake()
    {
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = MusicVolume;
        musicSource.clip = Resources.Load<AudioClip>("Music/" + MusicName);
        if (musicSource.clip != null) musicSource.Play();
    }

    // Ekran sesi: "pickup", "buy" gibi
    public static void Play(string name, float volume = 1f)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(name);
        if (clip != null) Instance.sfxSource.PlayOneShot(clip, volume * SfxVolume);
    }

    // Dünyadaki ses: uzaktaysa kısık duyulur (çöp düşmesi, sopa, yardımcı)
    public static void PlayAt(string name, Vector3 position, float volume = 1f)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(name);
        if (clip != null) AudioSource.PlayClipAtPoint(clip, position, volume * SfxVolume);
    }

    // Aynı dosyayı her seferinde diskten yüklememek için sakla
    private AudioClip GetClip(string name)
    {
        if (clips.TryGetValue(name, out AudioClip clip)) return clip;

        clip = Resources.Load<AudioClip>("Audio/" + name);
        if (clip == null) Debug.LogWarning("Ses bulunamadı: Resources/Audio/" + name);
        clips[name] = clip;
        return clip;
    }
}
