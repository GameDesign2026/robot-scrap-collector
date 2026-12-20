

using UnityEngine;

[System.Serializable]
public class PedestrianRoute
{
    public Vector3 start;
    public Vector3 end;

    public PedestrianRoute(Vector3 start, Vector3 end)
    {
        this.start = start;
        this.end = end;
    }
}

// SAHİBİ: Nagihan — saate göre yoldan yaya gönderir
public class PedestrianSpawner : MonoBehaviour
{
    [Header("Neler gelecek?")]
    [SerializeField] private GameObject[] pedestrianPrefabs;
    [SerializeField] private TrashTable trashTable;
    [SerializeField] private LandingMarker markerPrefab;

    [Header("Yollar")]
    [SerializeField]
    private PedestrianRoute[] routes =
    {
        new PedestrianRoute(new Vector3(-25f, 0f,  23f), new Vector3( 25f, 0f,  23f)),
        new PedestrianRoute(new Vector3(-25f, 0f, -23f), new Vector3( 25f, 0f, -23f)),
        new PedestrianRoute(new Vector3( 23f, 0f, -25f), new Vector3( 23f, 0f,  25f)),
        new PedestrianRoute(new Vector3(-23f, 0f, -25f), new Vector3(-23f, 0f,  25f)),
    };

    [Header("Yoğunluk")]
    [SerializeField]
    private AnimationCurve pedestriansPerHour = new AnimationCurve(
        new Keyframe(8f, 3f), new Keyframe(9f, 5f), new Keyframe(10f, 2f),
        new Keyframe(12f, 2f), new Keyframe(14f, 2f), new Keyframe(16f, 3f),
        new Keyframe(17f, 7f), new Keyframe(18f, 8f), new Keyframe(19f, 0f),
        new Keyframe(20f, 0f));
    [SerializeField] private float maxHourStep = 0.5f;

    [Header("Zorluk")]
    [SerializeField] private float difficultyPerDay = 0.15f;
    [SerializeField] private float maxDifficulty = 2.5f;
    [SerializeField] private float rareBoostPerDay = 0.1f;
    [SerializeField] private float maxRareBoost = 0.6f;

    [Header("Yaya davranışı")]
    [SerializeField] private float throwChance = 0.8f;
    [SerializeField] private Vector2 walkSpeedRange = new Vector2(1.2f, 1.8f);
    [SerializeField] private Vector2 throwPointRange = new Vector2(0.2f, 0.8f);

    [Header("Çöplerin düşebileceği alan")]
    [SerializeField] private Vector2 targetMin = new Vector2(-17f, -17f);
    [SerializeField] private Vector2 targetMax = new Vector2(17f, 17f);
    [SerializeField] private Collider[] noTargetZones;

    [Header("Test (Ali'nin saati yokken)")]
    [SerializeField] private bool useOwnTestClock = false;
    [SerializeField] private float testHoursPerSecond = 0.2f;

    private DayClock clock;
    private float lastHour;
    private float pending;
    private float difficulty = 1f;
    private float rareBoost = 0f;
    private float testHour = 8f;

    void Start()
    {
        clock = FindFirstObjectByType<DayClock>();
        lastHour = CurrentHour();
    }

    void Update()
    {
        if (useOwnTestClock)
        {
            testHour += testHoursPerSecond * Time.deltaTime;
            if (testHour >= 20f) testHour = 8f;
        }

        float hour = CurrentHour();
        float passed = hour - lastHour;
        lastHour = hour;

        // Saat ilerlemediyse ya da geri gittiyse (yeni gün): yaya yok
        if (passed <= 0f) return;

        // Saat SIÇRADIYSA (oyunun ilk karesi, çekici): bu kareyi yok say
        if (passed > maxHourStep) return;

        pending += pedestriansPerHour.Evaluate(hour) * difficulty * EventMultiplier() * passed;

        while (pending >= 1f)
        {
            pending -= 1f;
            SpawnOne();
        }
    }

    private float CurrentHour()
    {
        if (useOwnTestClock || clock == null) return testHour;
        return clock.GetHour();
    }

    public bool CanThrow()
    {
        if (useOwnTestClock || clock == null) return testHour < 19f;
        return clock.CanThrow();
    }

    private void SpawnOne()
    {
        if (pedestrianPrefabs == null || pedestrianPrefabs.Length == 0) return;
        if (routes == null || routes.Length == 0) return;

        PedestrianRoute route = routes[Random.Range(0, routes.Length)];
        bool reverse = Random.value < 0.5f;
        Vector3 from = reverse ? route.end : route.start;
        Vector3 to = reverse ? route.start : route.end;

        GameObject prefab = pedestrianPrefabs[Random.Range(0, pedestrianPrefabs.Length)];
        GameObject obj = Instantiate(prefab, from, Quaternion.identity, transform);

        Pedestrian pedestrian = obj.AddComponent<Pedestrian>();
        pedestrian.Init(this, from, to,
            Random.Range(walkSpeedRange.x, walkSpeedRange.y),
            Random.Range(throwPointRange.x, throwPointRange.y),
            Random.value < throwChance);
    }

    public bool TryPickTarget(out Vector3 target)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 point = new Vector3(
                Random.Range(targetMin.x, targetMax.x), 0f,
                Random.Range(targetMin.y, targetMax.y));

            if (IsInNoTargetZone(point)) continue;

            target = point;
            return true;
        }

        target = Vector3.zero;
        return false;
    }

    private bool IsInNoTargetZone(Vector3 point)
    {
        foreach (Collider zone in noTargetZones)
        {
            if (zone == null) continue;
            Vector3 test = point;
            test.y = zone.bounds.center.y;
            if (zone.bounds.Contains(test)) return true;
        }
        return false;
    }

    public TrashItem PickTrashPrefab()
    {
        if (trashTable == null) return null;
        TrashData data = trashTable.PickRandom(rareBoost + EventRareBonus());
        if (data == null) return null;
        return data.GetPrefab();
    }

    // Yaya çağırır: hedefe bir düşüş işareti koy
    public LandingMarker CreateMarker(Vector3 point, float flightTime)
    {
        if (markerPrefab == null) return null;

        // Zeminden 3 cm yukarıda: yolların ve çamurun üstünde kalsın
        Vector3 position = point + Vector3.up * 0.03f;
        LandingMarker marker = Instantiate(markerPrefab, position, Quaternion.identity);
        marker.Init(flightTime);
        return marker;
    }

    // ===== SÖZLEŞME =====

    // Ali'nin saati her yeni gün çağırır
    public void SetDifficulty(int day)
    {
        int extraDays = Mathf.Max(0, day - 1);

        difficulty = Mathf.Min(1f + extraDays * difficultyPerDay, maxDifficulty);
        rareBoost = Mathf.Min(extraDays * rareBoostPerDay, maxRareBoost);

        Debug.Log("Gün " + day + " zorluk: yaya ×" + difficulty + " · değerli çöp +" + Mathf.RoundToInt(rareBoost * 100) + "%");
    }

    public void ClearAll()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        pending = 0f; }
    // ===== W10: GÜNLÜK OLAYLAR =====
    private DayEventData CurrentEvent()
    {
        if (DayEventManager.Instance == null) return null;
        return DayEventManager.Instance.GetCurrent();
    }
    private float EventMultiplier()
    {
        DayEventData e = CurrentEvent();
        return e != null ? e.GetPedestrianMultiplier() : 1f;
    }
    private float EventRareBonus()
    {
        DayEventData e = CurrentEvent();
        return e != null ? e.GetRareBonus() : 0f;
    }
    // Yaya çağırır: rüzgârlı günde çöpün GERÇEKTEN düşeceği yer (halka eski yerde kalır)
    public Vector3 ApplyWind(Vector3 point)
    {
        DayEventData e = CurrentEvent();
        float wind = e != null ? e.GetWindStrength() : 0f;
        if (wind <= 0f) return point;
        Vector2 offset = Random.insideUnitCircle * wind;     // en fazla 'wind' metre, rastgele yöne
        Vector3 moved = point + new Vector3(offset.x, 0f, offset.y);
        moved.x = Mathf.Clamp(moved.x, targetMin.x, targetMax.x);   // bahçeden çıkmasın
        moved.z = Mathf.Clamp(moved.z, targetMin.y, targetMax.y);
        if (IsInNoTargetZone(moved)) return point;           // marketin dibine düşmesin
        return moved;
    }
}
