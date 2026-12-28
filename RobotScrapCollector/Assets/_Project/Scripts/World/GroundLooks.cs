using UnityEngine;

// SAHİBİ: Hamza — zemini güzelleştirir: çimen, toprak, yağ, patika ve yollar
// GardenDecor çağırır. Dokuları (texture) kod üretir, dışarıdan dosya gerekmez.
// Collider'lara ve oyun bölgelerine dokunmaz: çamur ve yağ yine aynı yerde yavaşlatır/hızlandırır.
public static class GroundLooks
{
    public static void Apply()
    {
        DressGround("Ground", 10f);                   // bahçe çimi (40 m): 4 m'de bir tekrar
        DressGround("OuterArea/OuterGround", 15f);    // dış çim (60 m)
        DressRoads();
        DressPaths();
        DressMud();
        DressOil();
    }

    // ===== ÇİMEN =====

    // Düz yeşil yerine hafif açık-koyu lekeli çim
    private static void DressGround(string path, float tiling)
    {
        Renderer r = FindRenderer(path);
        if (r == null) return;
        Material m = r.material;
        m.mainTexture = NoiseTexture(128, 0.82f, 1f, 6f, 23f);
        m.mainTextureScale = new Vector2(tiling, tiling);
    }

    // ===== YOLLAR =====

    // Asfalt dokusu ve ortada kesik beyaz şerit
    private static void DressRoads()
    {
        Texture2D asphalt = NoiseTexture(64, 0.85f, 1f, 18f, 5f);
        string[] roads = { "Road_North", "Road_South", "Road_East", "Road_West" };
        foreach (string name in roads)
        {
            Renderer r = FindRenderer("OuterArea/" + name);
            if (r == null) continue;

            Material m = r.material;
            m.mainTexture = asphalt;
            Vector3 size = r.bounds.size;
            m.mainTextureScale = new Vector2(Mathf.Max(size.x, size.z) / 3f, 1.5f);

            // Şerit çizgileri: yolun uzun ekseni boyunca 1.5 m çizgi, 1.5 m boşluk
            bool alongX = size.x > size.z;
            float length = alongX ? size.x : size.z;
            Vector3 c = r.bounds.center;
            for (float d = -length / 2f + 1f; d < length / 2f - 1f; d += 3f)
            {
                GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.Destroy(dash.GetComponent<Collider>());
                dash.name = "RoadLine";
                dash.transform.position = alongX ? new Vector3(c.x + d, 0.012f, c.z) : new Vector3(c.x, 0.012f, c.z + d);
                dash.transform.localScale = alongX ? new Vector3(1.5f, 0.004f, 0.12f) : new Vector3(0.12f, 0.004f, 1.5f);
                Renderer dr = dash.GetComponent<Renderer>();
                dr.material.color = new Color(0.92f, 0.9f, 0.8f);
                dr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }

    // ===== PATİKALAR =====

    // Düz bej şerit yerine çakıllı görünüm
    private static void DressPaths()
    {
        Texture2D gravel = NoiseTexture(64, 0.78f, 1f, 22f, 9f);
        string[] paths = { "Path_A", "Path_B", "Path_C" };
        foreach (string name in paths)
        {
            Renderer r = FindRenderer("GroundDetails/" + name);
            if (r == null) continue;
            Material m = r.material;
            m.mainTexture = gravel;
            Vector3 size = r.transform.lossyScale;
            m.mainTextureScale = new Vector2(size.x / 1.5f, size.z / 1.5f);
        }
    }

    // ===== ÇAMUR =====

    // Dikdörtgen yerine yuvarlak kenarlı çamur gölü, içinde parlayan su birikintileri
    private static void DressMud()
    {
        Transform details = FindTransform("GroundDetails");
        if (details == null) return;

        foreach (Transform zone in details)
        {
            if (!zone.name.StartsWith("Mud")) continue;
            Renderer old = zone.GetComponentInChildren<Renderer>();
            if (old == null) continue;

            Material mud = new Material(old.material);
            mud.color = new Color(0.45f, 0.29f, 0.15f);        // sıcak toprak kahvesi
            mud.mainTexture = NoiseTexture(64, 0.6f, 1f, 8f, 41f);
            mud.mainTextureScale = new Vector2(0.5f, 0.5f);   // dokular dünyada 2 m'de bir tekrar

            Transform visual = old.transform;
            Vector2 size = new Vector2(visual.localScale.x, visual.localScale.z);
            Vector3 center = visual.localPosition + Vector3.up * 0.012f;

            // Çamur ölçeklenirse (yağmur) bu da onunla büyüsün diye aynı ebeveyne koy
            MakeBlob(visual.parent, "MudShape", center, size * 0.98f, mud, 0.18f, zone.GetInstanceID());
            old.enabled = false;

            // Birkaç parlak, koyu su birikintisi
            Material puddle = new Material(old.material);
            puddle.mainTexture = null;
            puddle.color = new Color(0.3f, 0.32f, 0.33f);     // bulanık su
            puddle.SetFloat("_Smoothness", 0.92f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = center + new Vector3(Random.Range(-0.3f, 0.3f) * size.x, 0.004f, Random.Range(-0.3f, 0.3f) * size.y);
                float s = Random.Range(0.16f, 0.26f) * Mathf.Min(size.x, size.y);
                MakeBlob(visual.parent, "Puddle", p, new Vector2(s * 1.4f, s), puddle, 0.25f, zone.GetInstanceID() + i);
            }
        }
    }

    // ===== YAĞ =====

    // Koyu, parlak, gökkuşağı yansımalı yağ birikintisi
    private static void DressOil()
    {
        Transform details = FindTransform("GroundDetails");
        if (details == null) return;

        foreach (Transform patch in details)
        {
            if (!patch.name.StartsWith("OilPatch")) continue;
            Renderer old = patch.GetComponent<Renderer>();
            if (old == null) continue;

            Material oil = new Material(old.material);
            oil.color = Color.white;                  // renk dokudan gelsin
            oil.mainTexture = OilTexture(128);
            oil.mainTextureScale = new Vector2(0.4f, 0.4f);
            oil.SetFloat("_Smoothness", 0.7f);       // parlak ama gökyüzünü ayna gibi yansıtmasın

            Vector2 size = new Vector2(patch.localScale.x, patch.localScale.z);
            Vector3 center = patch.localPosition + Vector3.up * 0.012f;
            MakeBlob(patch.parent, "OilShape", center, size * 0.98f, oil, 0.22f, patch.GetInstanceID());
            old.enabled = false;
        }
    }

    // ===== YARDIMCILAR =====

    // Düz, kenarları dalgalı bir leke (elips + gürültü). Doku dünyada 1 m = 1 birim.
    private static void MakeBlob(Transform parent, string name, Vector3 localCenter, Vector2 size, Material mat, float wobble, int seed)
    {
        const int points = 48;
        Vector3[] verts = new Vector3[points + 1];
        Vector2[] uvs = new Vector2[points + 1];
        int[] tris = new int[points * 3];

        verts[0] = Vector3.zero;
        uvs[0] = Vector2.zero;
        float offset = (seed % 1000) * 0.37f;
        for (int i = 0; i < points; i++)
        {
            float a = i * Mathf.PI * 2f / points;
            float n = Mathf.PerlinNoise(Mathf.Cos(a) * 1.3f + offset, Mathf.Sin(a) * 1.3f + offset);
            float k = 1f - wobble + wobble * n;   // kenar 1 - wobble ile 1 arasında dalgalansın
            float x = Mathf.Cos(a) * size.x * 0.5f * k;
            float z = Mathf.Sin(a) * size.y * 0.5f * k;
            verts[i + 1] = new Vector3(x, 0f, z);
            uvs[i + 1] = new Vector2(x, z);

            tris[i * 3] = 0;
            tris[i * 3 + 1] = (i + 1) % points + 1;   // saat yönünde: yüz yukarı baksın
            tris[i * 3 + 2] = i + 1;
        }

        Mesh mesh = new Mesh { name = name };
        mesh.vertices = verts;
        mesh.uv = uvs;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localCenter;
        go.AddComponent<MeshFilter>().mesh = mesh;
        MeshRenderer r = go.AddComponent<MeshRenderer>();
        r.material = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // Gri tonlu gürültü: malzemenin rengiyle çarpılıp açık-koyu lekeler verir
    private static Texture2D NoiseTexture(int res, float min, float max, float scale, float seed)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res, v = (float)y / res;
                float n = 0.6f * TileNoise(u, v, scale * 0.35f, seed) + 0.4f * TileNoise(u, v, scale, seed + 7f);
                float g = Mathf.Lerp(min, max, n);
                tex.SetPixel(x, y, new Color(g, g, g, 1f));
            }
        }
        tex.Apply();
        return tex;
    }

    // Koyu yağ, üstünde ince gökkuşağı halkaları
    private static Texture2D OilTexture(int res)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res, v = (float)y / res;
                float n = TileNoise(u, v, 3f, 3f);
                float ring = Mathf.Abs(Mathf.Sin(n * 18f));                 // ince bantlar
                Color rainbow = Color.HSVToRGB(Mathf.Repeat(n * 2.5f, 1f), 0.6f, 0.22f);
                Color dark = new Color(0.03f, 0.03f, 0.04f);
                tex.SetPixel(x, y, Color.Lerp(rainbow, dark, Mathf.Clamp01(ring * 1.4f)));
            }
        }
        tex.Apply();
        return tex;
    }

    // Kenarlardan dikişsiz tekrar eden Perlin gürültüsü (0..1)
    private static float TileNoise(float u, float v, float scale, float seed)
    {
        float a = Mathf.PerlinNoise(u * scale + seed, v * scale + seed);
        float b = Mathf.PerlinNoise((u - 1f) * scale + seed, v * scale + seed);
        float c = Mathf.PerlinNoise(u * scale + seed, (v - 1f) * scale + seed);
        float d = Mathf.PerlinNoise((u - 1f) * scale + seed, (v - 1f) * scale + seed);
        float top = Mathf.Lerp(a, b, u);
        float bottom = Mathf.Lerp(c, d, u);
        return Mathf.Lerp(top, bottom, v);
    }

    private static Renderer FindRenderer(string path)
    {
        Transform t = FindTransform(path);
        return t != null ? t.GetComponent<Renderer>() : null;
    }

    private static Transform FindTransform(string path)
    {
        GameObject go = GameObject.Find(path);
        return go != null ? go.transform : null;
    }
}
