using UnityEngine;
// SAHİBİ: Nazife — yardımcı robotları doğurur ve listesini tutar
// İSKELET: Hamza açtı. Fonksiyon adlarını DEĞİŞTİRMEYİN, içini Nazife dolduracak.
public class HelperManager : MonoBehaviour
{
    public static HelperManager Instance;   // herkes HelperManager.Instance ile ulaşır
    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }
    public int GetCount() { return 0; }           // şu an kaç yardımcı var
    public int GetMaxCount() { return 3; }        // en fazla kaç tane alınabilir
    public bool SpawnHelper() { return false; }   // UpgradeShop çağırır: yeni yardımcı doğur
    public void SetAllPaused(bool paused) { }     // Ali'nin saati çağırır: hepsini durdur/başlat
}