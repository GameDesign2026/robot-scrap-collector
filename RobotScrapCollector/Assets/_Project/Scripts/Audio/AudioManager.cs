using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// SAHİBİ: Hamza — bütün sesler ve müzik buradan çalar
// Sahneye eklemeye gerek yok: oyun başlarken kendini yaratır.
// Sesler Resources/Audio, müzik Resources/Music, mixer Resources/GameMixer'dan yüklenir.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const string MusicName = "voxel_revolution";
    private const float MusicVolume = 0.3f;   // müzik efektlerin altında kalsın
    private const float SfxVolume = 0.8f;

    private AudioMixer mixer;                // W12: Music ve SFX grupları olan mixer
    private AudioMixerGroup musicGroup;
    private AudioMixerGroup sfxGroup;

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

        // W12: mixer'ı ve iki grubunu bul
        mixer = Resources.Load<AudioMixer>("GameMixer");
        if (mixer != null)
        {
            musicGroup = FindGroup("Music");
            sfxGroup = FindGroup("SFX");
        }
        else
        {
            Debug.LogWarning("Mixer bulunamadı: Resources/GameMixer");
        }

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.outputAudioMixerGroup = sfxGroup;       // W12: SFX slider'ı bunu kısar

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = MusicVolume;
        musicSource.outputAudioMixerGroup = musicGroup;   // W12: Müzik slider'ı bunu kısar
        musicSource.clip = Resources.Load<AudioClip>("Music/" + MusicName);
        if (musicSource.clip != null) musicSource.Play();
    }

    void Start()
    {
        // W12: kayıtlı ses ayarlarını uygula (mixer Awake'te yapılan değişikliği yok sayar)
        if (mixer == null) return;
        mixer.SetFloat("MusicVolume", VolumeSettings.ToDecibels(PlayerPrefs.GetFloat("music", 0.8f)));
        mixer.SetFloat("SfxVolume", VolumeSettings.ToDecibels(PlayerPrefs.GetFloat("sfx", 0.8f)));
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
        if (clip == null) return;

        // W12: geçici bir hoparlör; SFX grubuna bağlı ki slider bunu da kıssın
        GameObject temp = new GameObject("Sound_" + name);
        temp.transform.position = position;
        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume * SfxVolume;
        source.spatialBlend = 1f;                          // 3D: uzaktaysa kısık
        source.outputAudioMixerGroup = Instance.sfxGroup;
        source.Play();
        Destroy(temp, clip.length + 0.1f);                 // ses bitince kendini sil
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

    // W12: mixer'da adıyla grup bul (yoksa null)
    private AudioMixerGroup FindGroup(string groupName)
    {
        AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
        return groups.Length > 0 ? groups[0] : null;
    }
}
