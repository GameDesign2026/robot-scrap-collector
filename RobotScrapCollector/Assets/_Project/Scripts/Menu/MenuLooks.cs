using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// SAHİBİ: Hamza — ana menüyü süsler: ağaçlar, çiçekler, çimen, hafif kamera hareketi, başlık ve buton stili
// Sadece görünüş: butonların işlevi (MainMenu.cs) aynı kalır.
public class MenuLooks : MonoBehaviour
{
    private const string SceneName = "MainMenu";

    private static readonly string[] Trees = { "Nature/CommonTree_1", "Nature/CommonTree_2", "Nature/CommonTree_3", "Nature/CommonTree_4", "Nature/BirchTree_1", "Nature/PineTree_1", "Nature/PineTree_3" };
    private static readonly string[] Bushes = { "Nature/Bush_1", "Nature/Bush_2", "Nature/BushBerries_1" };
    private static readonly string[] Flowers = { "Nature/Flowers", "Nature/Plant_3", "Nature/Grass_2" };
    private static readonly string[] Tufts = { "Nature/Grass", "Nature/Grass_Short", "Nature/Grass_2" };
    private static readonly string[] Rocks = { "Nature/Rock_Moss_1", "Nature/Rock_Moss_2", "Nature/Rock_1" };

    // Hareket eden parçalar
    private Transform cam;
    private Vector3 camStart;
    private Quaternion camRot;
    private Transform robot;
    private Quaternion robotRot;
    private RectTransform title;
    private Vector2 titleStart;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != SceneName) return;
        new GameObject("MenuLooks").AddComponent<MenuLooks>();
    }

    void Start()
    {
        Random.State old = Random.state;
        Random.InitState(2027);

        DressGround();
        PlaceTrees();
        PlaceBushesAndFlowers();
        PlaceTufts();
        PlaceStreetProps();
        StyleTitle();
        StyleButtons();

        Random.state = old;

        if (Camera.main != null)
        {
            cam = Camera.main.transform;
            camStart = cam.position;
            camRot = cam.rotation;
        }
        GameObject r = GameObject.Find("MenuRobot");
        if (r != null) { robot = r.transform; robotRot = robot.rotation; }
    }

    // Kamera yavaşça süzülür, robot hafifçe sağa sola bakar, başlık nefes alır
    void Update()
    {
        float t = Time.unscaledTime;
        if (cam != null)
        {
            cam.position = camStart + new Vector3(Mathf.Sin(t * 0.21f) * 0.6f, Mathf.Sin(t * 0.33f) * 0.15f, 0f);
            cam.rotation = camRot * Quaternion.Euler(0f, Mathf.Sin(t * 0.21f) * -1.5f, 0f);
        }
        if (robot != null)
        {
            robot.rotation = robotRot * Quaternion.Euler(0f, Mathf.Sin(t * 0.5f) * 12f, 0f);
        }
        if (title != null)
        {
            title.anchoredPosition = titleStart + new Vector2(0f, Mathf.Sin(t * 1.4f) * 6f);
            title.localScale = Vector3.one * (1f + Mathf.Sin(t * 1.4f) * 0.012f);
        }
    }

    // ===== DÜNYA =====

    // Düz yeşil zemine hafif desenli bir çim dokusu
    private void DressGround()
    {
        GameObject ground = GameObject.Find("MenuGround");
        if (ground == null) return;
        Renderer r = ground.GetComponent<Renderer>();
        if (r == null) return;

        Material m = new Material(r.sharedMaterial);
        Color baseColor = m.color;
        m.color = Color.white;
        m.mainTexture = GrassTexture(64, baseColor);
        m.mainTextureScale = new Vector2(30f, 30f);
        m.SetFloat("_Smoothness", 0.05f);
        r.sharedMaterial = m;
    }

    // Çitin arkasında ve yanlarında ağaç sırası
    private void PlaceTrees()
    {
        for (int i = 0; i < 16; i++)
        {
            float x = Mathf.Lerp(-22f, 22f, i / 15f) + Random.Range(-1f, 1f);
            Place(Pick(Trees), new Vector3(x, 0f, Random.Range(11f, 17f)), Random.Range(4.5f, 6.5f));
        }
        for (int i = 0; i < 5; i++)
        {
            float z = Mathf.Lerp(-6f, 8f, i / 4f) + Random.Range(-0.8f, 0.8f);
            Place(Pick(Trees), new Vector3(Random.Range(-19f, -15f), 0f, z), Random.Range(4.5f, 6.5f));
            Place(Pick(Trees), new Vector3(Random.Range(15f, 19f), 0f, z), Random.Range(4.5f, 6.5f));
        }
    }

    // Arka çitin dibine çalılar, bahçenin köşelerine çiçek öbekleri
    private void PlaceBushesAndFlowers()
    {
        for (int i = 0; i < 7; i++)
        {
            float x = Mathf.Lerp(-9f, 9f, i / 6f) + Random.Range(-0.6f, 0.6f);
            if (x > 5.5f) continue;   // sağ arkada yaya duruyor
            Place(Pick(Bushes), new Vector3(x, 0f, Random.Range(6.2f, 7.2f)), Random.Range(0.8f, 1.2f));
        }

        Vector3[] corners = { new Vector3(-8.5f, 0f, 3.5f), new Vector3(8.5f, 0f, 3.5f), new Vector3(-8.5f, 0f, -3.6f), new Vector3(8.2f, 0f, -3.6f) };
        foreach (Vector3 c in corners)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = c + new Vector3(Random.Range(-0.9f, 0.9f), 0f, Random.Range(-0.7f, 0.7f));
                Place(Pick(Flowers), p, Random.Range(0.35f, 0.55f));
            }
        }

        Place(Pick(Rocks), new Vector3(-6.5f, 0f, 2.5f), 0.45f);
        Place(Pick(Rocks), new Vector3(6.8f, 0f, 1.2f), 0.35f);
    }

    // Bahçeye serpilmiş küçük çim tutamları (robotun ve butonların önü boş kalır)
    private void PlaceTufts()
    {
        for (int i = 0; i < 70; i++)
        {
            Vector3 p = new Vector3(Random.Range(-9.5f, 9.5f), 0f, Random.Range(-4.6f, 4.6f));
            if (Mathf.Abs(p.x - -2.5f) < 1.6f && Mathf.Abs(p.z - -3f) < 1.6f) continue;   // robotun yeri
            GameObject t = Place(Pick(Tufts), p, Random.Range(0.2f, 0.35f));
            if (t != null) SetShadows(t, false);
        }
        for (int i = 0; i < 60; i++)
        {
            Vector3 p = new Vector3(Random.Range(-25f, 25f), 0f, Random.Range(6f, 20f));
            GameObject t = Place(Pick(Tufts), p, Random.Range(0.25f, 0.4f));
            if (t != null) SetShadows(t, false);
        }
    }

    // Oyundaki şehirden parçalar: arka köşede bir sokak lambası ve çöp konteyneri
    private void PlaceStreetProps()
    {
        Place("Roads/light-curved", new Vector3(-11.5f, 0f, 7.5f), 4.5f, 180f);
        Place("Roads/dumpster", new Vector3(11.8f, 0f, 6.8f), 1.3f, 200f);
    }

    // ===== ARAYÜZ =====

    // Başlık: koyu kontur ve gölge, altına kısa bir slogan
    private void StyleTitle()
    {
        GameObject go = GameObject.Find("MenuCanvas/Title");
        if (go == null) return;
        TMP_Text text = go.GetComponent<TMP_Text>();
        if (text == null) return;

        title = go.GetComponent<RectTransform>();
        titleStart = title.anchoredPosition;

        Material m = text.fontMaterial;   // bu yazıya özel kopya
        text.outlineWidth = 0.22f;
        text.outlineColor = new Color32(70, 40, 10, 255);
        m.EnableKeyword("UNDERLAY_ON");
        m.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.45f));
        m.SetFloat("_UnderlayOffsetX", 0.6f);
        m.SetFloat("_UnderlayOffsetY", -0.6f);
        m.SetFloat("_UnderlaySoftness", 0.3f);

        // Slogan
        GameObject sub = new GameObject("Subtitle", typeof(RectTransform));
        sub.transform.SetParent(go.transform.parent, false);
        RectTransform rt = sub.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = titleStart + new Vector2(0f, -95f);
        rt.sizeDelta = new Vector2(1400f, 60f);

        TextMeshProUGUI s = sub.AddComponent<TextMeshProUGUI>();
        s.font = text.font;
        s.text = "Bahçeyi temizle, hurdayı topla, robotunu geliştir!";
        s.fontSize = 40;
        s.fontStyle = FontStyles.Bold;
        s.alignment = TextAlignmentOptions.Center;
        s.color = Color.white;
        Material sm = s.fontMaterial;
        s.outlineWidth = 0.3f;
        s.outlineColor = new Color32(30, 45, 30, 255);
        sm.EnableKeyword("UNDERLAY_ON");
        sm.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.6f));
        sm.SetFloat("_UnderlaySoftness", 0.4f);
        sm.SetFloat("_UnderlayDilate", 0.3f);
        sm.SetFloat("_UnderlayOffsetY", -0.5f);
    }

    // Butonlar: Başla yeşil (marketin tentesi gibi), Çıkış koyu; altın çerçeve, gölge, üstüne gelince büyüme
    private void StyleButtons()
    {
        Style("MenuCanvas/StartButton", new Color(0.18f, 0.55f, 0.3f));
        Style("MenuCanvas/QuitButton", new Color(0.2f, 0.26f, 0.38f));
    }

    private void Style(string path, Color color)
    {
        GameObject go = GameObject.Find(path);
        if (go == null) return;
        Button button = go.GetComponent<Button>();
        Image image = go.GetComponent<Image>();
        if (image != null) image.color = Color.white;   // renk artık butonun ColorBlock'unda

        if (button != null)
        {
            ColorBlock cb = button.colors;
            cb.normalColor = color;
            cb.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
            cb.selectedColor = color;
            cb.pressedColor = Color.Lerp(color, Color.black, 0.25f);
            cb.fadeDuration = 0.08f;
            button.colors = cb;
        }

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 0.84f, 0.31f, 0.95f);
        outline.effectDistance = new Vector2(3f, -3f);

        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.4f);
        shadow.effectDistance = new Vector2(0f, -8f);

        go.AddComponent<MenuButtonHover>();
    }

    // ===== YARDIMCILAR =====

    // Modeli yükle: boyu = height, tabanı yerde
    private GameObject Place(string path, Vector3 position, float height, float yaw = -1f)
    {
        GameObject prefab = Resources.Load<GameObject>("Decor/" + path);
        if (prefab == null) return null;

        GameObject go = Instantiate(prefab, transform);
        go.transform.position = position;
        float y = yaw < 0f ? Random.Range(0f, 360f) : yaw;
        go.transform.rotation = Quaternion.Euler(0f, y, 0f) * go.transform.rotation;

        Bounds b = WorldBounds(go);
        go.transform.localScale *= height / Mathf.Max(b.size.y, 0.001f);
        b = WorldBounds(go);
        go.transform.position += new Vector3(0f, position.y - b.min.y, 0f);
        return go;
    }

    private static Bounds WorldBounds(GameObject go)
    {
        Renderer[] parts = go.GetComponentsInChildren<Renderer>();
        Bounds b = parts[0].bounds;
        foreach (Renderer r in parts) b.Encapsulate(r.bounds);
        return b;
    }

    private static void SetShadows(GameObject go, bool on)
    {
        foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
        {
            r.shadowCastingMode = on ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    private static string Pick(string[] list)
    {
        return list[Random.Range(0, list.Length)];
    }

    // Zemin rengi etrafında açık-koyu lekeler (kenarları birbirine uyan Perlin gürültüsü)
    private static Texture2D GrassTexture(int res, Color baseColor)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res, v = (float)y / res;
                float n = TileNoise(u, v, 4f) * 0.6f + TileNoise(u, v, 11f) * 0.4f;
                Color c = baseColor * Mathf.Lerp(0.82f, 1.1f, n);
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return tex;
    }

    private static float TileNoise(float u, float v, float scale)
    {
        float a = Mathf.PerlinNoise(u * scale, v * scale);
        float b = Mathf.PerlinNoise((u - 1f) * scale, v * scale);
        float c = Mathf.PerlinNoise(u * scale, (v - 1f) * scale);
        float d = Mathf.PerlinNoise((u - 1f) * scale, (v - 1f) * scale);
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }
}
