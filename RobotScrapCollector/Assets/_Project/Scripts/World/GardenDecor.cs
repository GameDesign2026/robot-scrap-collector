using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// SAHİBİ: Hamza — Main'in görünüşünü hazır modellerle güzelleştirir
// 1) bahçenin dışı: ağaç, çalı, taş, çiçek   2) bahçe içi köşelerde küçük süsler
// 3) engel taşları: gerçek taş   4) çöpler: Food Kit modelleri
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
    private static readonly string[] HazardRocks = { "Nature/Rock_Moss_1", "Nature/Rock_Moss_2", "Nature/Rock_Moss_3", "Nature/Rock_2" };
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

        Random.state = oldState;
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

    // ===== YARDIMCILAR =====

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
