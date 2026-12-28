using UnityEngine;
using UnityEngine.SceneManagement;

// SAHİBİ: Hamza — robotlara Quaternius rover modeli giydirir (sadece görünüş)
// Eski küpler gizlenir; collider, script ve Animator aynen kalır. Model Visual'ın altında olduğu için animasyonlar ona da uygulanır.
public class RobotLooks : MonoBehaviour
{
    private const string PlayerModel = "Robots/Rover_1";
    private const string HelperModel = "Robots/Rover_Round";
    private const string AtlasName = "Robots/Atlas_Robot";
    private const string ModelName = "RoverModel";

    private float checkTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Sahne yüklenince (Start'lardan önce): ana robotu giydir, yardımcıları izleyecek nesneyi kur
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) Dress(player.transform, PlayerModel, 1.35f, 0f);

        if (Object.FindFirstObjectByType<RobotLooks>() == null)
        {
            new GameObject("RobotLooks").AddComponent<RobotLooks>();
        }
    }

    // Yardımcılar sonradan doğuyor: yarım saniyede bir yenilerini giydir
    void Update()
    {
        checkTimer -= Time.deltaTime;
        if (checkTimer > 0f) return;
        checkTimer = 0.5f;

        foreach (HelperRobot helper in FindObjectsByType<HelperRobot>(FindObjectsSortMode.None))
        {
            Dress(helper.transform, HelperModel, 0.9f, 0f);
        }
    }

    // Robotun Visual'ındaki küpleri gizle, yerine modeli koy
    public static void Dress(Transform robot, string modelPath, float length, float yaw)
    {
        Transform visual = robot.Find("Visual");
        if (visual == null) return;
        if (visual.Find(ModelName) != null) return;   // zaten giydirilmiş

        GameObject prefab = Resources.Load<GameObject>(modelPath);
        Texture2D atlas = Resources.Load<Texture2D>(AtlasName);
        if (prefab == null || atlas == null) return;

        // Eski parçalar: gövde, paletler, kafa, göz (yük sandığı hariç, o oyunda görünmeye devam eder)
        Renderer[] all = visual.GetComponentsInChildren<Renderer>(true);
        System.Collections.Generic.List<Renderer> oldParts = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer r in all)
        {
            if (!IsUnder(r.transform, "CargoBox", visual)) oldParts.Add(r);
        }
        if (oldParts.Count == 0) return;
        Bounds oldBounds = BoundsIn(oldParts.ToArray(), visual);

        // Modeli Visual'ın çocuğu yap
        GameObject copy = Instantiate(prefab, visual);
        copy.name = ModelName;
        copy.transform.localPosition = Vector3.zero;
        copy.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * prefab.transform.localRotation;

        // Tek malzeme: eski gövdenin malzemesinin kopyası + Quaternius renk atlası (gövdesi sarıya boyanmış)
        Material material = new Material(oldParts[0].sharedMaterial);
        material.color = Color.white;
        material.mainTexture = atlas;
        material.SetFloat("_Smoothness", 0.35f);
        foreach (Renderer r in copy.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++) mats[i] = material;
            r.sharedMaterials = mats;
        }

        // Boyut: modelin uzun kenarı = length
        Bounds b = BoundsIn(copy.GetComponentsInChildren<Renderer>(), visual);
        float longSide = Mathf.Max(b.size.x, b.size.z);
        copy.transform.localScale *= length / Mathf.Max(longSide, 0.001f);

        // Konum: ortası eski küplerin ortasında, tabanı yerde
        b = BoundsIn(copy.GetComponentsInChildren<Renderer>(), visual);
        Vector3 shift = new Vector3(oldBounds.center.x - b.center.x, oldBounds.min.y - b.min.y, oldBounds.center.z - b.center.z);
        copy.transform.localPosition += shift;

        Material dark = DarkMaterial(oldParts);
        foreach (Renderer r in oldParts) r.enabled = false;

        // Ana robot: sopayı tutan kol ve tekerlek tozu
        if (modelPath == PlayerModel)
        {
            AddBatArm(robot, visual, dark);
            AddWheelDust(robot, b, shift);
        }

        // Yardımcının durum ışığı modelin içinde kalmasın: tepesine al
        Transform statusLight = robot.Find("StatusLight");
        if (statusLight != null)
        {
            float top = oldBounds.min.y + b.size.y;
            statusLight.localPosition = new Vector3(statusLight.localPosition.x, top + 0.1f, statusLight.localPosition.z);
        }
    }

    // ===== SOPA KOLU =====

    // Sopa robotun ortasından dönüyor: oraya bir taret, sopanın sapına da onu tutan bir kol koy
    private static void AddBatArm(Transform robot, Transform visual, Material dark)
    {
        Transform bat = robot.Find("Bat");
        if (bat == null) return;
        Vector3 pivot = bat.localPosition;

        // Taret: gövdeden sopanın dönme noktasına çıkan direk + eklem (Visual'ın altında: FPS'te gizlenir)
        const float shoulderY = 0.45f;
        Part(PrimitiveType.Cylinder, visual, "ArmPost", new Vector3(pivot.x, (shoulderY + pivot.y) * 0.5f, pivot.z),
             new Vector3(0.14f, (pivot.y - shoulderY) * 0.5f, 0.14f), dark);
        // Omuz: gövdenin yanından direğin dibine yatay bir kiriş
        float bodyX = pivot.x * 0.4f;
        Part(PrimitiveType.Cube, visual, "ArmShoulder", new Vector3((bodyX + pivot.x) * 0.5f, shoulderY, pivot.z),
             new Vector3(Mathf.Abs(pivot.x - bodyX) + 0.12f, 0.12f, 0.16f), dark);
        Part(PrimitiveType.Sphere, visual, "ArmJoint", pivot, Vector3.one * 0.2f, dark);

        // Kol: sopanın çocuğu, sopayla birlikte döner; ucundaki kıskaç sapı tutar
        Part(PrimitiveType.Cube, bat, "Arm", new Vector3(0f, 0f, 0.24f), new Vector3(0.1f, 0.1f, 0.38f), dark);
        Part(PrimitiveType.Cube, bat, "ArmClamp", new Vector3(0f, 0f, 0.44f), new Vector3(0.15f, 0.15f, 0.1f), dark);
    }

    private static void Part(PrimitiveType type, Transform parent, string name, Vector3 localPos, Vector3 localScale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Object.Destroy(go.GetComponent<Collider>());
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = localScale;
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Eski paletlerin koyu malzemesi (yoksa gövdenin kopyası, koyu gri)
    private static Material DarkMaterial(System.Collections.Generic.List<Renderer> parts)
    {
        foreach (Renderer r in parts)
        {
            if (r.name.Contains("Track")) return r.sharedMaterial;
        }
        Material m = new Material(parts[0].sharedMaterial);
        m.color = new Color(0.17f, 0.17f, 0.17f);
        return m;
    }

    // ===== TEKERLEK TOZU =====

    // Arka tekerleklerin arkasına iki toz kaynağı koy; hızına göre WheelDust açar/kapar
    private static void AddWheelDust(Transform robot, Bounds model, Vector3 shift)
    {
        Rigidbody rb = robot.GetComponent<Rigidbody>();
        if (rb == null) return;

        Vector3 center = model.center + shift;
        float rearZ = center.z - model.size.z * 0.42f;
        float sideX = model.size.x * 0.36f;

        ParticleSystem left = WheelDust.MakeEmitter(robot, new Vector3(-sideX, 0.12f, rearZ));
        ParticleSystem right = WheelDust.MakeEmitter(robot, new Vector3(sideX, 0.12f, rearZ));
        robot.gameObject.AddComponent<WheelDust>().Init(rb, left, right);
    }

    // t, adı name olan bir nesnenin altında mı? (stop'a kadar yukarı bakar)
    private static bool IsUnder(Transform t, string name, Transform stop)
    {
        while (t != null && t != stop)
        {
            if (t.name == name) return true;
            t = t.parent;
        }
        return false;
    }

    // Renderer'ların kapladığı kutu, space'in yerel ekseninde
    private static Bounds BoundsIn(Renderer[] parts, Transform space)
    {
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
}
