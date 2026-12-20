
using UnityEngine;
// SAHİBİ: Nagihan — her sabah bir olay seçer
public class DayEventManager : MonoBehaviour
{
    public static DayEventManager Instance;
    [SerializeField] private DayEventData normalDay;   // 1. gün hep bu
    [SerializeField] private DayEventData[] events;    // 2. günden itibaren bunlardan biri
    [Header("Test (Main'de BOŞ kalsın)")]
    [SerializeField] private DayEventData forceEvent;  // doluysa her gün bu
    private DayEventData current;
    void Awake()
    {
        Instance = this;
        current = forceEvent != null ? forceEvent : normalDay;
    }
    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
    // Ali'nin saati her günün başında çağırır
    public DayEventData PickNewEvent(int day)
    {
        if (forceEvent != null) current = forceEvent;
        else if (day <= 1) current = normalDay;          // ilk gün sakin
        else current = PickWeighted();
        if (current != null) Debug.Log("Gün " + day + " olayı: " + current.GetDisplayName());
        return current;
    }
    public DayEventData GetCurrent()
    {
        return current;
    }
    // TrashTable'daki yöntem: şansı büyük olan daha sık çıkar
    private DayEventData PickWeighted()
    {
        if (events == null || events.Length == 0) return normalDay;
        float total = 0f;
        foreach (DayEventData e in events)
        {
            if (e != null) total += e.GetChance();
        }
        if (total <= 0f) return normalDay;
        float roll = Random.Range(0f, total);
        float cumulative = 0f;
        foreach (DayEventData e in events)
        {
            if (e == null) continue;
            cumulative += e.GetChance();
            if (roll < cumulative) return e;
        }
        return normalDay;
    }
}