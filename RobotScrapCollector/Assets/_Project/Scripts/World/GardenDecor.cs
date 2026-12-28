using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// SAHİBİ: Hamza — bahçenin dışını ağaç, çalı, taş ve çiçekle süsler
// Sahneye eklemeye gerek yok: Main açılınca kendini kurar.
// Modeller Resources/Decor'dan yüklenir. Hepsi bahçenin dışında, collider yok: oyuna karışmaz.
public class GardenDecor : MonoBehaviour
{
    private const string SceneName = "Main";
    private const int Seed = 2026;   // her oyunda aynı düzen

    private static readonly string[] Trees = { "tree_oak", "tree_default", "tree_detailed", "tree_fat", "tree_pineRoundA", "tree_cone" };
    private static readonly string[] Bushes = { "plant_bushLarge", "plant_bushDetailed" };
    private static readonly string[] Rocks = { "rock_largeA", "rock_smallA" };
    private static readonly string[] Flowers = { "flower_redA", "flower_yellowA", "flower_purpleA" };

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

        Random.state = oldState;
    }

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

    private string Pick(string[] names)
    {
        return names[Random.Range(0, names.Length)];
    }

    // Modeli koy, boyunu 'height' metreye ayarla, tabanını yere oturt
    private void Spawn(string modelName, Vector3 spot, float height, bool castShadow)
    {
        GameObject prefab = Resources.Load<GameObject>("Decor/" + modelName);
        if (prefab == null)
        {
            Debug.LogWarning("Model bulunamadı: Resources/Decor/" + modelName);
            return;
        }

        GameObject copy = Instantiate(prefab, spot, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);

        Renderer[] parts = copy.GetComponentsInChildren<Renderer>();
        if (parts.Length == 0) return;

        Bounds bounds = parts[0].bounds;
        foreach (Renderer part in parts)
        {
            bounds.Encapsulate(part.bounds);
            if (!castShadow) part.shadowCastingMode = ShadowCastingMode.Off;
        }

        // Modelin gerçek boyu ne olursa olsun istediğimiz boya getir
        float scale = height / Mathf.Max(bounds.size.y, 0.001f);
        copy.transform.localScale *= scale;

        // Büyütünce taban kayar: tekrar yere oturt
        float bottom = spot.y + (bounds.min.y - spot.y) * scale;
        copy.transform.position += Vector3.up * (spot.y - bottom);
    }
}
