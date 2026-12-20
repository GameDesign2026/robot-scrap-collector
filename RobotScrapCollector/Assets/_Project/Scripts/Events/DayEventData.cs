using UnityEngine;
// SAHİBİ: Nagihan — bir günlük olayın verisi
[CreateAssetMenu(menuName = "Robot Scrap/Day Event", fileName = "DE_New")]
public class DayEventData : ScriptableObject
{
    [Header("Duyuru (Ali'nin bandı)")]
    [SerializeField] private string displayName = "Normal Gün";
    [SerializeField, TextArea] private string description = "";
    [SerializeField] private Color color = new Color(0.2f, 0.25f, 0.3f);
    [Header("Etkiler")]
    [SerializeField] private float pedestrianMultiplier = 1f;   // festival 2
    [SerializeField] private float rareBonus = 0f;              // değerli çöp bonusu (festival 0.5)
    [SerializeField] private float windStrength = 0f;           // çöp en fazla kaç metre sapar (rüzgâr 3)
    [SerializeField] private float mudScale = 1f;               // çamur büyüklüğü (yağmur 1.6)
    [Header("Seçilme")]
    [SerializeField] private float chance = 1f;                 // ağırlık: büyük = sık
    public string GetDisplayName() { return displayName; }
    public string GetDescription() { return description; }
    public Color GetColor() { return color; }
    public float GetPedestrianMultiplier() { return pedestrianMultiplier; }
    public float GetRareBonus() { return rareBonus; }
    public float GetWindStrength() { return windStrength; }
    public float GetMudScale() { return mudScale; }
    public float GetChance() { return chance; }
    // Inspector'da saçma değer girilirse düzelt
    void OnValidate()
    {
    }
}