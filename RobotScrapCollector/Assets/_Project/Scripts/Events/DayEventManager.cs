using UnityEngine;
// SAHİBİ: Nagihan — her sabah bir olay seçer
// İSKELET: Hamza açtı. Fonksiyon adlarını DEĞİŞTİRMEYİN, içini Nagihan dolduracak.
public class DayEventManager : MonoBehaviour
{
    public static DayEventManager Instance;   // herkes DayEventManager.Instance ile ulaşır
    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }
    // Ali'nin saati her günün başında çağırır. Seçilen olayı döndürür (null olabilir!)
    public DayEventData PickNewEvent(int day) { return null; }
    // Bugünün olayı (null olabilir!)
    public DayEventData GetCurrent() { return null; }
}