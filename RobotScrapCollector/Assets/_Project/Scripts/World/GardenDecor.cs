using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// SAHİBİ: Hamza — Main'in görünüşünü Kenney modelleriyle güzelleştirir
// 1) bahçenin dışına ağaç, çalı, taş, çiçek  2) çite tahta çit  3) engel taşlarına gerçek taş
// Sahneye eklemeye gerek yok: Main açılınca kendini kurar. Modeller Resources/Decor'dan yüklenir.
// Sadece görünüş değişir: collider'lara, scriptlere, NavMesh'e dokunulmaz.
public class GardenDecor : MonoBehaviour
{
    private const string SceneName = "Main";
    private const int Seed = 2026;   // her oyunda aynı düzen

    private static readonly string[] Trees = { "tree_oak", "tree_default", "tree_detailed", "tree_fat", "tree_pineRoundA", "tree_cone" };
    private static readonly string[] Bushes = { "plant_bushLarge", "plant_bushDetailed" };
    private static readonly string[] Rocks = { "rock_largeA", "rock_smallA" };
    private static readonly string[] Flowers = { "flower_redA", "flower_yellowA", "flower_purpleA" };
    private static readonly string[] HazardRocks = { "rock_largeA", "rock_largeB", "rock_largeC", "rock_largeD" };
    private const string FencePiece = "fence_planks";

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
        UpgradeFence();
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
        for (float t = -19.5f; t <= 19.5f; t += 1.3f)
        {
            for (int side = 0; side < 4; side++)
            {
                if (Random.value < 0.3f) continue;   // biraz boşluk kalsın
                Vector3 spot = SidePoint(side, Random.Range(20.35f, 20.75f), t + Random.Range(-0.3f, 0.3f));
                Spawn(Pick(Flowers), spot, Random.Range(0.4f, 0.6f), false);
            }
        }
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

    // ===== 2) ÇİT =====

    // Her 10 m'lik çit parçasının küplerini gizle, yerine 4 tahta çit koy
    private void UpgradeFence()
    {
        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            // Çit parçasını çocuklarının adından tanı (FenceSegment prefabı)
            if (t.Find("Rail_Top") == null || t.Find("Post_A") == null) continue;

            HideRenderers(t);   // collider kalır: robot yine çitten geçemez

            const int pieces = 4;
            const float length = 10f;
            for (int i = 0; i < pieces; i++)
            {
                GameObject piece = Load(FencePiece, t);
                if (piece == null) return;

                piece.transform.localPosition = Vector3.zero;

                // Model uzunlamasına Z'deyse 90° çevir: uzun kenar segmentin X'ine otursun
                Bounds b = LocalBounds(piece, t);
                bool turned = b.size.z > b.size.x;
                if (turned)
                {
                    piece.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * piece.transform.localRotation;
                    b = LocalBounds(piece, t);
                }

                // Uzunluk 2.5 m, yükseklik 1 m (eski çitle aynı)
                float stretch = (length / pieces) / Mathf.Max(b.size.x, 0.001f);
                float grow = 1f / Mathf.Max(b.size.y, 0.001f);
                Vector3 s = piece.transform.localScale;
                piece.transform.localScale = new Vector3(s.x * stretch, s.y * grow, s.z * grow);
                if (turned)
                    piece.transform.localScale = new Vector3(s.x * grow, s.y * grow, s.z * stretch);

                float centerX = (i + 0.5f) * (length / pieces);
                SitOnGround(piece, t, centerX, 0f, 0f);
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

    // ===== YARDIMCILAR =====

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
    private Bounds LocalBounds(GameObject go, Transform space)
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
