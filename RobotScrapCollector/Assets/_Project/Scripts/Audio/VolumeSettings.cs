using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// SAHİBİ: Hamza — duraklatma menüsündeki müzik ve efekt ses ayarı (W10 dersindeki gibi)
public class VolumeSettings : MonoBehaviour
{
    // mixer ve duraklatma menüsündeki iki slider
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        // geçen seferki değerler, ilk seferde 0.8
        musicSlider.value = PlayerPrefs.GetFloat("music", 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat("sfx", 0.8f);
        SetMusic(musicSlider.value);
        SetSfx(sfxSlider.value);

        // slider oynayınca bu fonksiyonlar çalışsın
        musicSlider.onValueChanged.AddListener(SetMusic);
        sfxSlider.onValueChanged.AddListener(SetSfx);
    }

    public void SetMusic(float value)
    {
        mixer.SetFloat("MusicVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("music", value);
    }

    public void SetSfx(float value)
    {
        mixer.SetFloat("SfxVolume", ToDecibels(value));
        PlayerPrefs.SetFloat("sfx", value);
    }

    // slider 0..1 → mixer için desibel (1 → 0 dB, 0.5 → −6 dB, 0 → −80 dB)
    public static float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }
}
