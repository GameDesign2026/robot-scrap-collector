using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// SAHİBİ: Hamza — Main'in görünüşünü hazır modellerle güzelleştirir
// 1) bahçenin dışı: ağaç, çalı, taş, çiçek   2) bahçe içi köşelerde küçük süsler
// 3) engel taşları: gerçek taş   4) çöpler: Food Kit modelleri
// 5) yol lambaları ve çöp konteynerleri   6) market tentesi   7) konteyner   8) gökyüzü
// 9) zemin: çim, toprak, yağ, patika, yollar (GroundLooks.cs)   10) çim öbekleri
// Sahneye eklemeye gerek yok: Main açılınca kendini kurar. Modeller Resources/Decor'dan yüklenir.
// Sadece görünüş değişir: collider'lara, scriptlere, NavMesh'e dokunulmaz.
public class GardenDecor : MonoBehaviour
{
    private const string SceneName = "Main";
    private const int Seed = 2026;   // her oyunda aynı düzen

    // Quaternius Ultimate Nature Pack
    private static readonly string[] Trees = { "Nature/CommonTree_1", "Nature/CommonTree_2", "Nature/CommonTree_3", "Nature/CommonTree_4", "Nature/BirchTree_1", "Nature/PineTree_1", "Nature/PineTree_3" };
    private static readonly string[] Bushes = { "Nature/Bush_1", "Nature/Bush_2", "Nature/BushBerries_1" };
    private static readonly string[] Rocks = { "Nature/Rock_1", "Nature/Rock_2", "Nature/Rock_Moss_1" };
    private static readonly string[] Flowers = { "Nature/Flowers", "Nature/Flowers", "Nature/Plant_3", "Nature/Grass_2" };
    private static readonly string[] GrassTufts = { "Nature/Grass", "Nature/Grass_Short", "Nature/Grass_2" };
    private static readonly string[] HazardRocks = { "Nature/Rock_Moss_1", "Nature/Rock_Moss_2", "Nature/Rock_Moss_3" };
    // Kenney City Kit modelleri
    private const string Lamp = "Roads/light-curved";
    private const string Dumpster = "Roads/dumpster";
    private const string Awning = "Commercial/detail-awning-wide";
    private const string ShippingContainer = "Industrial/shipping-container-a";

    private const float LampHeight = 4.5f;
    private const float MaxRockHeight = 0.6f;   // engel taşlarının en fazla boyu
    private Light[] lampLights;   // akşam yanacak ışıklar
    private DayClock clock;

    // Bahçe içi süslerin yeri: çöplerin düşebildiği alanın (±17 m) dışında, çitin dibinde.
    // Kuzeybatı köşesi yok: orada market var.
    private static readonly Vector3[] GardenCorners =
    {
        new Vector3(18.4f, 0f, 18.4f),
        new Vector3(18.4f, 0f, -18.4f),
        new Vector3(-18.4f, 0f, -18.4f),
        new Vector3(18.6f, 0f, -2f),
        new Vector3(-18.6f, 0f, -7f),
    };

    // Oyun açılınca bir kez: sahne yüklendikçe haber al
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySky();   // menüde de oyunda da aynı gökyüzü
        if (scene.name != SceneName) return;
        new GameObject("GardenDecor").AddComponent<GardenDecor>();
    }

    void Start()
    {
        // Oyunun kendi rastgeleliğini bozmamak için durumu sakla, sonra geri koy
        Random.State oldState = Random.state;
        Random.InitState(Seed);

        PlaceTreeRing();
        PlaceFlowerStrip();
        PlaceGardenCorners();
        UpgradeHazardRocks();
        PlaceStreetLamps();
        PlaceDumpsters();
        DressMarket();
        UpgradeContainer();
        GroundLooks.Apply();
        MarketLooks.Apply();   // market binası: tuğla, pencere, çatı
        ScatterGrass();

        Random.state = oldState;
        clock = FindFirstObjectByType<DayClock>();
    }

    // Lambalar akşam yavaşça yansın (16:30 → 18:30)
    void Update()
    {
        if (lampLights == null || clock == null) return;
        float glow = Mathf.InverseLerp(16.5f, 18.5f, clock.GetHour());
        foreach (Light l in lampLights) l.intensity = glow * 2f;
    }

    // ===== 1) BAHÇENİN DIŞI =====

    // Yolun dışındaki halka (yol 21–25 m, zemin 30 m'ye kadar)
    private void PlaceTreeRing()
    {
        for (float t = -28f; t <= 28f; t += 3.5f)
        {
            for (int side = 0; side < 4; side++)
            {
                float distance = Random.Range(26.5f, 28.3f);
                float along = t + Random.Range(-1f, 1f);
                Vector3 spot = SidePoint(side, distance, along);

                float roll = Random.value;
                if (roll < 0.6f) Spawn(Pick(Trees), spot, Random.Range(4.5f, 6.5f), true);
                else if (roll < 0.85f) Spawn(Pick(Bushes), spot, Random.Range(1.0f, 1.5f), true);
                else Spawn(Pick(Rocks), spot, Random.Range(0.6f, 1.2f), true);
            }
        }
    }

    // Çitle yol arasındaki ince şerit (20–21 m)
    private void PlaceFlowerStrip()
    {
        for (float t = -19.5f; t <= 19.5f; t += 1.6f)
        {
            for (int side = 0; side < 4; side++)
            {
                if (Random.value < 0.35f) continue;   // biraz boşluk kalsın
                Vector3 spot = SidePoint(side, Random.Range(20.4f, 20.7f), t + Random.Range(-0.3f, 0.3f));
                Spawn(Pick(Flowers), spot, Random.Range(0.35f, 0.5f), false);
            }
        }
    }

    // ===== 2) BAHÇE İÇİ =====

    // Her köşeye küçük bir grup: ortada çalı ya da kütük, yanında çiçekler
    private void PlaceGardenCorners()
    {
        foreach (Vector3 center in GardenCorners)
        {
            if (Random.value < 0.7f) Spawn(Pick(Bushes), center, Random.Range(0.7f, 0.9f), true);
            else Spawn("Nature/TreeStump", center, 0.5f, true);

            for (int i = 0; i < 3; i++)
            {
                Vector3 spot = center + new Vector3(Random.Range(-0.9f, 0.9f), 0f, Random.Range(-0.9f, 0.9f));
                spot.x = Mathf.Clamp(spot.x, -19.3f, 19.3f);   // çitin içinde kalsın
                spot.z = Mathf.Clamp(spot.z, -19.3f, 19.3f);
                Spawn("Nature/Flowers", spot, Random.Range(0.35f, 0.45f), false);
            }
        }
    }

    // ===== 3) ENGEL TAŞLARI =====

    // Nazife'nin taşlarındaki basık küreyi gizle, yerine gerçek taş modeli koy
    private void UpgradeHazardRocks()
    {
        foreach (RockHazard rock in FindObjectsByType<RockHazard>(FindObjectsSortMode.None))
        {
            Transform visual = rock.transform.Find("Wobble/Visual");
            if (visual == null) continue;

            Transform wobble = visual.parent;   // sallanma animasyonu bunu oynatıyor
            Bounds old = LocalBounds(visual.gameObject, wobble);
            HideRenderers(visual);

            GameObject model = Load(Pick(HazardRocks), wobble);
            if (model == null) continue;
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * model.transform.localRotation;

            // Eski taşın genişliğine getir (biraz daha büyük, göze çarpsın)
            Bounds b = LocalBounds(model, wobble);
            float oldWidth = Mathf.Max(old.size.x, old.size.z);
            float newWidth = Mathf.Max(b.size.x, b.size.z);
            model.transform.localScale *= oldWidth * 1.15f / Mathf.Max(newWidth, 0.001f);

            // Uzun taş modelleri dev görünmesin: boyu en fazla 0.6 m
            b = LocalBounds(model, wobble);
            if (b.size.y > MaxRockHeight)
            {
                // Modelin hangi kendi ekseni yukarı bakıyorsa onu kısalt (bazı modeller yatık gelir)
                Vector3 up = wobble.up;
                float dx = Mathf.Abs(Vector3.Dot(model.transform.right, up));
                float dy = Mathf.Abs(Vector3.Dot(model.transform.up, up));
                float dz = Mathf.Abs(Vector3.Dot(model.transform.forward, up));
                float k = MaxRockHeight / b.size.y;
                Vector3 s = model.transform.localScale;
                if (dy >= dx && dy >= dz) s.y *= k;
                else if (dz >= dx) s.z *= k;
                else s.x *= k;
                model.transform.localScale = s;
            }

            SitOnGround(model, wobble, old.center.x, old.center.z, 0f);
        }
    }

    // ===== 4) ÇÖPLER =====

    // TrashItem Awake'te çağırır: çöpün küpünü gizle, yerine Food Kit modeli koy
    public static void DressTrash(Transform visual, string objectName)
    {
        string model = null;
        if (objectName.Contains("Apple")) model = "Food/apple";
        else if (objectName.Contains("Can")) model = "Food/soda-can-crushed";
        else if (objectName.Contains("Coffee")) model = "Food/cup-coffee";
        if (model == null) return;   // telefon gibi modeli olmayanlar olduğu gibi kalır

        GameObject prefab = Resources.Load<GameObject>("Decor/" + model);
        if (prefab == null) return;

        Renderer old = visual.GetComponent<Renderer>();
        if (old == null) return;
        Bounds oldBounds = LocalBounds(old.gameObject, visual);
        old.enabled = false;

        // Modeli Visual'ın çocuğu yap: büyüme, sallanma, gizlenme kendiliğinden ona da uygulanır
        GameObject copy = Instantiate(prefab, visual);
        copy.transform.localPosition = Vector3.zero;

        // Eski küpün en büyük kenarına getir (biraz büyük, uzaktan seçilsin)
        Bounds b = LocalBounds(copy, visual);
        float oldSize = Mathf.Max(oldBounds.size.x, Mathf.Max(oldBounds.size.y, oldBounds.size.z));
        float newSize = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
        copy.transform.localScale *= oldSize * 1.2f / Mathf.Max(newSize, 0.001f);

        // Ortasını eski küpün ortasına koy
        b = LocalBounds(copy, visual);
        copy.transform.position += visual.TransformVector(oldBounds.center - b.center);
    }

    // ===== 5) YOL LAMBALARI VE ÇÖP KONTEYNERLERİ =====

    // Yolların dış kenarına, kolu bahçeye bakan lambalar (yol 21–25 m arası)
    private void PlaceStreetLamps()
    {
        System.Collections.Generic.List<Light> lights = new System.Collections.Generic.List<Light>();
        float[] spots = { -15f, -5f, 5f, 15f };
        float[] yaws = { 0f, 180f, 90f, -90f };   // kuzey, güney, doğu, batı: kol hep içeri baksın

        for (int side = 0; side < 4; side++)
        {
            foreach (float along in spots)
            {
                Vector3 pos = SidePoint(side, 25.4f, along);
                GameObject lamp = SpawnFixed(Lamp, pos, yaws[side], LampHeight);
                if (lamp == null) return;

                // Lambanın başı: direğin tepesinde, kolun ucunda (modelin ölçüsüne göre)
                Vector3 head = pos + Quaternion.Euler(0f, yaws[side], 0f) * new Vector3(0f, LampHeight * 0.9f, -LampHeight * 0.29f);
                Light l = new GameObject("LampLight").AddComponent<Light>();
                l.transform.SetParent(lamp.transform, true);
                l.transform.position = head;
                l.type = LightType.Point;
                l.range = 8f;
                l.color = new Color(1f, 0.82f, 0.55f);
                l.intensity = 0f;
                l.shadows = LightShadows.None;
                lights.Add(l);
            }
        }
        lampLights = lights.ToArray();
    }

    // Kaldırıma iki çöp konteyneri: hurda toplayan bir oyuna yakışır
    private void PlaceDumpsters()
    {
        SpawnFixed(Dumpster, SidePoint(0, 25.9f, 10f), 180f, 1.3f);
        SpawnFixed(Dumpster, SidePoint(2, 25.9f, -10f), 90f, 1.3f);
    }

    // ===== 6) MARKET TENTESİ =====

    // Kapının üstüne yeşil tente: duvar yüzü z = 9.0, kapı x −15.5…−12.5, tabela 3.1 m'den başlıyor
    private void DressMarket()
    {
        GameObject awning = Load(Awning, transform);
        if (awning == null) return;
        awning.transform.position = Vector3.zero;

        Bounds b = LocalBounds(awning, transform);
        Vector3 s = awning.transform.localScale;
        awning.transform.localScale = new Vector3(
            s.x * 4.2f / Mathf.Max(b.size.x, 0.001f),    // 4.2 m geniş (kapıdan biraz geniş)
            s.y * 3.0f / Mathf.Max(b.size.y, 0.001f),    // üstü 3 m'de, tabelanın altında
            s.z * 1.4f / Mathf.Max(b.size.z, 0.001f));   // 1.4 m dışarı çıksın

        // Arka kenarı duvara yapışsın, ortası kapının ortasında
        b = LocalBounds(awning, transform);
        Vector3 shift = new Vector3(-14f - b.center.x, 0f - b.min.y, 9.0f - b.max.z);
        awning.transform.position += shift;
    }

    // ===== 7) KONTEYNER =====

    // Bahçedeki gri kutu konteyneri gerçek bir yük konteyneriyle değiştir (collider kalır)
    private void UpgradeContainer()
    {
        GameObject old = GameObject.Find("Props/Container");
        if (old == null) return;
        Renderer r = old.GetComponent<Renderer>();
        if (r == null) return;

        Bounds target = r.bounds;
        r.enabled = false;

        GameObject model = Load(ShippingContainer, transform);
        if (model == null) return;
        model.transform.position = target.center;

        // Model eski kutunun tam ölçüsüne gelsin
        Bounds b = LocalBounds(model, transform);
        if ((b.size.x > b.size.z) != (target.size.x > target.size.z))
        {
            model.transform.rotation = Quaternion.Euler(0f, 90f, 0f) * model.transform.rotation;
            b = LocalBounds(model, transform);
        }
        Vector3 s = model.transform.localScale;
        Vector3 ratio = new Vector3(target.size.x / Mathf.Max(b.size.x, 0.001f),
                                    target.size.y / Mathf.Max(b.size.y, 0.001f),
                                    target.size.z / Mathf.Max(b.size.z, 0.001f));
        if (Mathf.Abs(model.transform.eulerAngles.y - 90f) < 1f) ratio = new Vector3(ratio.z, ratio.y, ratio.x);
        model.transform.localScale = Vector3.Scale(s, ratio);
        SitOnGround(model, transform, target.center.x, target.center.z, target.min.y);
    }

    // ===== 10) ÇİM ÖBEKLERİ =====

    // Bahçeye ve dışarıya alçak çim öbekleri: yol, patika, çamur, yağ, taş ve marketin üstüne gelmesin
    private void ScatterGrass()
    {
        System.Collections.Generic.List<Bounds> keepClear = new System.Collections.Generic.List<Bounds>();
        AddBounds(keepClear, "GroundDetails", 1.6f);   // çamur yağmurda büyüyor: geniş pay bırak
        AddBounds(keepClear, "Props", 1f);
        AddBounds(keepClear, "Factory", 1f);
        foreach (RockHazard rock in FindObjectsByType<RockHazard>(FindObjectsSortMode.None))
            keepClear.Add(new Bounds(rock.transform.position, new Vector3(2.4f, 10f, 2.4f)));

        // Bahçenin içi
        int placed = 0;
        for (int tries = 0; tries < 400 && placed < 110; tries++)
        {
            Vector3 spot = new Vector3(Random.Range(-19f, 19f), 0f, Random.Range(-19f, 19f));
            if (IsBlocked(spot, keepClear)) continue;
            Spawn(Pick(GrassTufts), spot, Random.Range(0.2f, 0.35f), false);
            placed++;
        }

        // Dışarıdaki halka (yolun ötesi)
        for (int i = 0; i < 90; i++)
        {
            Vector3 spot = SidePoint(Random.Range(0, 4), Random.Range(25.6f, 29.5f), Random.Range(-29f, 29f));
            Spawn(Pick(GrassTufts), spot, Random.Range(0.25f, 0.4f), false);
        }
    }

    // Bir objenin altındaki bütün görünen parçaların kutularını listeye ekle (biraz büyüterek)
    private void AddBounds(System.Collections.Generic.List<Bounds> list, string path, float grow)
    {
        GameObject root = GameObject.Find(path);
        if (root == null) return;
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
        {
            Bounds b = r.bounds;
            b.size = new Vector3(b.size.x * grow + 0.6f, 10f, b.size.z * grow + 0.6f);
            list.Add(b);
        }
    }

    private bool IsBlocked(Vector3 spot, System.Collections.Generic.List<Bounds> list)
    {
        foreach (Bounds b in list)
        {
            if (b.Contains(new Vector3(spot.x, b.center.y, spot.z))) return true;
        }
        return false;
    }

    // ===== 8) GÖKYÜZÜ =====

    // Unity'nin güneşe bağlı gökyüzü, oyunun renklerine göre: güneş döndükçe sabah mavi, akşam turuncu olur
    private static void ApplySky()
    {
        Shader shader = Shader.Find("Skybox/Procedural");
        if (shader == null) return;

        Material sky = new Material(shader);
        sky.SetFloat("_SunDisk", 2f);               // yumuşak güneş
        sky.SetFloat("_SunSize", 0.05f);
        sky.SetFloat("_SunSizeConvergence", 4f);
        sky.SetFloat("_AtmosphereThickness", 0.75f);
        sky.SetColor("_SkyTint", new Color(0.42f, 0.6f, 0.95f));
        sky.SetColor("_GroundColor", new Color(0.42f, 0.45f, 0.4f));
        sky.SetFloat("_Exposure", 1.2f);

        RenderSettings.skybox = sky;   // ortam ışığına dokunmuyoruz: sahne eskisi kadar aydınlık kalsın
    }

    // ===== YARDIMCILAR =====

    // Modeli sabit yöne bakacak şekilde koy, boyunu ayarla, yere oturt
    private GameObject SpawnFixed(string modelName, Vector3 spot, float yaw, float height)
    {
        GameObject copy = Load(modelName, transform);
        if (copy == null) return null;

        copy.transform.position = spot;
        copy.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * copy.transform.rotation;

        Bounds b = LocalBounds(copy, transform);
        copy.transform.localScale *= height / Mathf.Max(b.size.y, 0.001f);

        // Direk tam 'spot'ta dursun diye sadece yüksekliği düzelt
        b = LocalBounds(copy, transform);
        copy.transform.position += Vector3.up * (spot.y - b.min.y);
        return copy;
    }


    // Modeli koy, boyunu 'height' metreye ayarla, tabanını yere oturt
    private void Spawn(string modelName, Vector3 spot, float height, bool castShadow)
    {
        GameObject copy = Load(modelName, transform);
        if (copy == null) return;

        copy.transform.position = spot;
        copy.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * copy.transform.rotation;

        Bounds b = LocalBounds(copy, transform);
        copy.transform.localScale *= height / Mathf.Max(b.size.y, 0.001f);
        SitOnGround(copy, transform, spot.x, spot.z, 0f);

        if (!castShadow) SetShadows(copy, false);
    }

    // Kare halkanın bir kenarında nokta: 0 kuzey, 1 güney, 2 doğu, 3 batı
    private Vector3 SidePoint(int side, float distance, float along)
    {
        switch (side)
        {
            case 0: return new Vector3(along, 0f, distance);
            case 1: return new Vector3(along, 0f, -distance);
            case 2: return new Vector3(distance, 0f, along);
            default: return new Vector3(-distance, 0f, along);
        }
    }

    private string Pick(string[] names)
    {
        return names[Random.Range(0, names.Length)];
    }

    private GameObject Load(string modelName, Transform parent)
    {
        GameObject prefab = Resources.Load<GameObject>("Decor/" + modelName);
        if (prefab == null)
        {
            Debug.LogWarning("Model bulunamadı: Resources/Decor/" + modelName);
            return null;
        }
        return Instantiate(prefab, parent);
    }

    // Objenin bütün parçalarını kapsayan kutu, 'space'in kendi eksenlerinde
    private static Bounds LocalBounds(GameObject go, Transform space)
    {
        Renderer[] parts = go.GetComponentsInChildren<Renderer>();
        bool first = true;
        Bounds result = new Bounds();
        foreach (Renderer part in parts)
        {
            Bounds w = part.bounds;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3(
                    (i & 1) == 0 ? w.min.x : w.max.x,
                    (i & 2) == 0 ? w.min.y : w.max.y,
                    (i & 4) == 0 ? w.min.z : w.max.z);
                Vector3 local = space.InverseTransformPoint(corner);
                if (first) { result = new Bounds(local, Vector3.zero); first = false; }
                else result.Encapsulate(local);
            }
        }
        return result;
    }

    // Objeyi 'space' içinde (x, z) noktasına ortala, tabanını groundY'ye oturt
    private void SitOnGround(GameObject go, Transform space, float x, float z, float groundY)
    {
        Bounds b = LocalBounds(go, space);
        Vector3 shift = new Vector3(x - b.center.x, groundY - b.min.y, z - b.center.z);
        go.transform.position += space.TransformVector(shift);
    }

    private void HideRenderers(Transform root)
    {
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>()) r.enabled = false;
    }

    private void SetShadows(GameObject go, bool on)
    {
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
            r.shadowCastingMode = on ? ShadowCastingMode.On : ShadowCastingMode.Off;
    }
}
