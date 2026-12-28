using UnityEngine;
using UnityEngine.Rendering;

// SAHİBİ: Hamza — robot giderken arka tekerleklerden hafif toz çıkar (sadece görünüş)
public class WheelDust : MonoBehaviour
{
    private const float MinSpeed = 0.6f;       // bundan yavaşsa toz yok
    private const float RatePerSpeed = 3.5f;   // her 1 m/s için saniyede kaç parçacık

    private static Material dustMaterial;

    private Rigidbody rb;
    private ParticleSystem left;
    private ParticleSystem right;

    public void Init(Rigidbody body, ParticleSystem leftDust, ParticleSystem rightDust)
    {
        rb = body;
        left = leftDust;
        right = rightDust;
    }

    void Update()
    {
        if (rb == null) return;

        Vector3 v = rb.linearVelocity;
        bool onGround = Mathf.Abs(v.y) < 1f;
        v.y = 0f;
        float speed = v.magnitude;

        float rate = (onGround && speed > MinSpeed) ? speed * RatePerSpeed : 0f;
        SetRate(left, rate);
        SetRate(right, rate);
    }

    private static void SetRate(ParticleSystem ps, float rate)
    {
        if (ps == null) return;
        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = rate;
    }

    // Tek bir toz kaynağı: kısa ömürlü, büyüyerek solan açık kahverengi bulutçuklar
    public static ParticleSystem MakeEmitter(Transform parent, Vector3 localPosition)
    {
        GameObject go = new GameObject("WheelDust");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.55f);
        main.startColor = new Color(0.72f, 0.62f, 0.48f, 0.75f);
        main.gravityModifier = -0.04f;                              // hafifçe yükselsin
        main.simulationSpace = ParticleSystemSimulationSpace.World; // robot gidince geride kalsın
        main.maxParticles = 60;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.1f;

        // Zamanla sol, büyü
        ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient fade = new Gradient();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        color.color = fade;

        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.6f));

        ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = DustMaterial();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        ps.Play();
        return ps;
    }

    // Yumuşak, yuvarlak, yarı saydam parçacık malzemesi (bir kez yapılır)
    private static Material DustMaterial()
    {
        if (dustMaterial != null) return dustMaterial;

        Texture2D puff = SoftCircle(64);
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader != null)
        {
            dustMaterial = new Material(shader);
            dustMaterial.SetFloat("_Surface", 1f);   // saydam
            dustMaterial.SetFloat("_Blend", 0f);     // alpha karışımı
            dustMaterial.SetOverrideTag("RenderType", "Transparent");
            dustMaterial.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            dustMaterial.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            dustMaterial.SetInt("_ZWrite", 0);
            dustMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            dustMaterial.renderQueue = (int)RenderQueue.Transparent;
            dustMaterial.SetTexture("_BaseMap", puff);
            dustMaterial.SetColor("_BaseColor", Color.white);
        }
        else
        {
            dustMaterial = new Material(Shader.Find("Sprites/Default"));
            dustMaterial.mainTexture = puff;
        }
        return dustMaterial;
    }

    private static Texture2D SoftCircle(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half)) / half;
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Sqrt(a)));
            }
        }
        tex.Apply();
        return tex;
    }
}
