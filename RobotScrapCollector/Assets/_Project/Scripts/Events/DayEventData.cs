using UnityEngine;
// SAHİBİ: Nagihan — bir günlük olayın verisi (TrashData gibi bir dosya)
// İSKELET: Hamza açtı. Fonksiyon adlarını DEĞİŞTİRMEYİN, alanları Nagihan ekleyecek.
[CreateAssetMenu(menuName = "Robot Scrap/Day Event", fileName = "DE_New")]
public class DayEventData : ScriptableObject
{
    public string GetDisplayName() { return "Normal Gün"; }   // banttaki başlık
    public string GetDescription() { return ""; }             // banttaki açıklama
    public Color GetColor() { return Color.white; }           // bandın rengi
    public float GetPedestrianMultiplier() { return 1f; }     // yaya çarpanı (festival 2)
    public float GetRareBonus() { return 0f; }                // değerli çöp bonusu
    public float GetWindStrength() { return 0f; }             // rüzgâr: çöp kaç metre sapar
    public float GetMudScale() { return 1f; }                 // çamur büyüklüğü (yağmur 1.6)
}