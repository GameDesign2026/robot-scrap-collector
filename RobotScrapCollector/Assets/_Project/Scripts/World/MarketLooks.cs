using UnityEngine;

// SAHİBİ: Hamza — market binasını süsler: tuğla duvar, pencereler, çatı detayları, şemsiyeler
// Duvarların collider'larına dokunmaz: robot ve yardımcılar içeri yine aynı kapıdan girer.
public static class MarketLooks
{
    // Duvarların dış yüzleri (Factory prefabındaki ölçülerden)
    private const float West = -19.0f, East = -9.0f, South = 9.0f, North = 19.0f;
    private const float WallTop = 5.0f, RoofTop = 5.4f;

    private static Material frameMat, glassMat, stoneMat, darkMat;

    public static void Apply()
    {
        Transform factory = FindRoot("Factory");
        if (factory == null) return;

        BrickWalls(factory);
        MakeMaterials(factory);
        Windows();
        Trims();
        Roof();
        Parasols();
    }

    // ===== 1) TUĞLA DUVARLAR =====

    private static void BrickWalls(Transform factory)
    {
        Texture2D bricks = null;
        foreach (Transform child in factory)
        {
            if (!child.name.StartsWith("Wall_")) continue;
            Renderer r = child.GetComponent<Renderer>();
            if (r == null) continue;

            if (bricks == null) bricks = BrickTexture(r.sharedMaterial.color);

            // Doku 2 m x 1 m alanı kaplar: duvarın boyuna göre tekrar etsin
            Vector3 s = child.lossyScale;
            Material m = new Material(r.sharedMaterial);
            m.color = Color.white;
            m.mainTexture = bricks;
            m.mainTextureScale = new Vector2(Mathf.Max(s.x, s.z) / 2f, s.y / 1f);
            m.SetFloat("_Smoothness", 0.1f);
            r.sharedMaterial = m;
        }
    }

    // Kaydırmalı tuğla sırası: 4 sıra x 4 tuğla, arada açık renk harç
    private static Texture2D BrickTexture(Color wall)
    {
        const int W = 256, H = 128, rows = 4, perRow = 4, mortar = 3;
        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;

        Color mortarColor = new Color(0.78f, 0.74f, 0.68f);
        int brickH = H / rows, brickW = W / perRow;
        System.Random random = new System.Random(7);
        float[,] shade = new float[rows, perRow + 1];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c <= perRow; c++)
                shade[r, c] = 0.88f + (float)random.NextDouble() * 0.2f;

        for (int y = 0; y < H; y++)
        {
            int row = y / brickH;
            int offset = (row % 2 == 0) ? 0 : brickW / 2;
            for (int x = 0; x < W; x++)
            {
                int bx = (x + offset) % W;
                int col = bx / brickW;
                bool isMortar = (y % brickH) < mortar || (bx % brickW) < mortar;
                Color c = isMortar ? mortarColor : wall * shade[row, col];
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        return tex;
    }

    // ===== 2) PENCERELER =====

    private static void MakeMaterials(Transform factory)
    {
        Renderer any = factory.GetComponentInChildren<Renderer>();
        Material baseMat = any.sharedMaterial;

        frameMat = Colored(baseMat, new Color(0.92f, 0.91f, 0.88f), 0.2f);
        glassMat = Colored(baseMat, new Color(0.32f, 0.45f, 0.58f), 0.92f);
        stoneMat = Colored(baseMat, new Color(0.8f, 0.79f, 0.76f), 0.15f);
        darkMat = Colored(baseMat, new Color(0.3f, 0.3f, 0.32f), 0.2f);
    }

    private static void Windows()
    {
        // Yan duvarlar: ikişer pencere
        foreach (float z in new[] { 11.6f, 16.4f })
        {
            Window(new Vector3(West, 2.6f, z), Vector3.left, 1.7f, 1.3f);
            Window(new Vector3(East, 2.6f, z), Vector3.right, 1.7f, 1.3f);
        }
        // Arka duvar
        foreach (float x in new[] { -16.5f, -11.5f })
        {
            Window(new Vector3(x, 2.6f, North), Vector3.forward, 1.7f, 1.3f);
        }
        // Ön cephe: kapının iki yanı
        Window(new Vector3(-17.3f, 2.3f, South), Vector3.back, 1.5f, 1.5f);
        Window(new Vector3(-10.7f, 2.3f, South), Vector3.back, 1.5f, 1.5f);
    }

    // Duvar yüzeyine yapışık: cam, çerçeve, ortada haç, altta denizlik
    private static void Window(Vector3 center, Vector3 outward, float width, float height)
    {
        GameObject root = new GameObject("MarketWindow");
        root.transform.position = center + outward * 0.02f;
        root.transform.rotation = Quaternion.LookRotation(outward);
        Transform t = root.transform;

        const float f = 0.1f;   // çerçeve kalınlığı
        Box(t, new Vector3(0f, 0f, 0.01f), new Vector3(width, height, 0.03f), glassMat);
        Box(t, new Vector3(0f, (height + f) / 2f, 0.05f), new Vector3(width + 2 * f, f, 0.08f), frameMat);
        Box(t, new Vector3(0f, -(height + f) / 2f, 0.05f), new Vector3(width + 2 * f, f, 0.08f), frameMat);
        Box(t, new Vector3(-(width + f) / 2f, 0f, 0.05f), new Vector3(f, height, 0.08f), frameMat);
        Box(t, new Vector3((width + f) / 2f, 0f, 0.05f), new Vector3(f, height, 0.08f), frameMat);
        Box(t, new Vector3(0f, 0f, 0.05f), new Vector3(0.06f, height, 0.05f), frameMat);
        Box(t, new Vector3(0f, 0f, 0.05f), new Vector3(width, 0.06f, 0.05f), frameMat);
        Box(t, new Vector3(0f, -(height / 2f + f + 0.04f), 0.1f), new Vector3(width + 0.4f, 0.08f, 0.2f), stoneMat);
    }

    // ===== 3) SÜPÜRGELİK VE KORNİŞ =====

    // Duvarın dibinde koyu bir şerit, tepesinde açık renk bir korniş
    private static void Trims()
    {
        const float o = 0.06f;   // duvardan ne kadar dışarı taşsın
        // Korniş: 4 kenar
        Band(new Vector3((West + East) / 2f, WallTop - 0.15f, South - o / 2f), new Vector3(East - West + 2 * o, 0.3f, o), stoneMat);
        Band(new Vector3((West + East) / 2f, WallTop - 0.15f, North + o / 2f), new Vector3(East - West + 2 * o, 0.3f, o), stoneMat);
        Band(new Vector3(West - o / 2f, WallTop - 0.15f, (South + North) / 2f), new Vector3(o, 0.3f, North - South), stoneMat);
        Band(new Vector3(East + o / 2f, WallTop - 0.15f, (South + North) / 2f), new Vector3(o, 0.3f, North - South), stoneMat);

        // Süpürgelik: kapı boşluğu (x -15.5 ile -12.5 arası) hariç
        Band(new Vector3(-17.25f, 0.2f, South - o / 2f), new Vector3(3.5f + o, 0.4f, o), darkMat);
        Band(new Vector3(-10.75f, 0.2f, South - o / 2f), new Vector3(3.5f + o, 0.4f, o), darkMat);
        Band(new Vector3((West + East) / 2f, 0.2f, North + o / 2f), new Vector3(East - West + 2 * o, 0.4f, o), darkMat);
        Band(new Vector3(West - o / 2f, 0.2f, (South + North) / 2f), new Vector3(o, 0.4f, North - South), darkMat);
        Band(new Vector3(East + o / 2f, 0.2f, (South + North) / 2f), new Vector3(o, 0.4f, North - South), darkMat);
    }

    // ===== 4) ÇATI =====

    // Çatı kenarına alçak korkuluk, üstüne güneş panelleri ve bir tank
    private static void Roof()
    {
        const float min = -19.4f, max = -8.6f, zMin = 8.6f, zMax = 19.4f, h = 0.35f, th = 0.2f;
        float y = RoofTop + h / 2f;
        Band(new Vector3((min + max) / 2f, y, zMin), new Vector3(max - min, h, th), stoneMat);
        Band(new Vector3((min + max) / 2f, y, zMax), new Vector3(max - min, h, th), stoneMat);
        Band(new Vector3(min, y, (zMin + zMax) / 2f), new Vector3(th, h, zMax - zMin), stoneMat);
        Band(new Vector3(max, y, (zMin + zMax) / 2f), new Vector3(th, h, zMax - zMin), stoneMat);

        Model("Decor/Industrial/solar-panel-landscape-group", new Vector3(-16f, RoofTop, 15.5f), 4f, 0f);
        Model("Decor/Industrial/solar-panel-landscape-group", new Vector3(-11.8f, RoofTop, 15.5f), 4f, 0f);
        Model("Decor/Industrial/detail-tank", new Vector3(-13.5f, RoofTop, 11.2f), 2.6f, 90f);
    }

    // ===== 5) ŞEMSİYELER =====

    // Girişin iki yanında, pencerelerin önünde birer masa-şemsiye
    private static void Parasols()
    {
        Model("Decor/Commercial/detail-parasol-a", new Vector3(-17.3f, 0f, 7.9f), 2.0f, 0f);
        Model("Decor/Commercial/detail-parasol-b", new Vector3(-10.7f, 0f, 7.9f), 2.0f, 0f);
    }

    // ===== YARDIMCILAR =====

    private static Material Colored(Material source, Color color, float smoothness)
    {
        Material m = new Material(source);
        m.mainTexture = null;
        m.color = color;
        m.SetFloat("_Smoothness", smoothness);
        return m;
    }

    private static void Box(Transform parent, Vector3 localPos, Vector3 size, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void Band(Vector3 center, Vector3 size, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(go.GetComponent<Collider>());
        go.name = "MarketTrim";
        go.transform.position = center;
        go.transform.localScale = size;
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Kenney modelini yükle: en geniş kenarı = width, tabanı y'de, ortası center'da
    private static void Model(string path, Vector3 center, float width, float yaw)
    {
        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab == null) return;

        GameObject go = Object.Instantiate(prefab);
        go.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * go.transform.rotation;

        Bounds b = WorldBounds(go);
        float size = Mathf.Max(b.size.x, b.size.z);
        go.transform.localScale *= width / Mathf.Max(size, 0.001f);

        b = WorldBounds(go);
        go.transform.position += new Vector3(center.x - b.center.x, center.y - b.min.y, center.z - b.center.z);
    }

    private static Bounds WorldBounds(GameObject go)
    {
        Renderer[] parts = go.GetComponentsInChildren<Renderer>();
        Bounds b = parts[0].bounds;
        foreach (Renderer r in parts) b.Encapsulate(r.bounds);
        return b;
    }

    private static Transform FindRoot(string name)
    {
        GameObject go = GameObject.Find(name);
        return go != null ? go.transform : null;
    }
}
