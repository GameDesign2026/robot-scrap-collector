using UnityEngine;
using UnityEngine.AI;

// SAHİBİ: Sümeyra — yardımcı robotun beyni
// Fonksiyon adları sözleşme: Init, Toggle, IsWorking, SetPaused DEĞİŞMESİN
public class HelperRobot : MonoBehaviour
{
    private enum State { Idle, GoingToTrash, ReturningToMarket, Off }

    [SerializeField] private float pickupDistance = 0.9f;   // çöpe bu kadar yaklaşınca alır
    [SerializeField] private float dropDistance = 1.2f;     // teslim noktasına bu kadar yaklaşınca teslim eder
    [SerializeField] private float searchInterval = 0.5f;   // boştayken kaç saniyede bir çöp arasın
    [SerializeField] private float giveUpTime = 15f;        // W11: bir çöpe en fazla bu kadar sn

    [Header("Sandbox testi (Main'de KAPALI kalsın)")]
    [SerializeField] private bool initOnStartForTest = false;
    [SerializeField] private Transform testDropPoint;

    private NavMeshAgent agent;
    private Renderer statusLight;
    private State state = State.Idle;
    private TrashItem target;      // gittiğim çöp
    private TrashItem carried;     // taşıdığım çöp
    private Vector3 dropPoint;     // marketteki teslim noktası
    private RobotStorage storage;  // scrap'in gideceği yer (ana robot)
    private bool initialized;
    private bool paused;
    private float searchTimer;
    private float goingTimer;      // W11: bu çöpe kaç saniyedir gidiyorum

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        Transform lightObject = transform.Find("StatusLight");
        if (lightObject != null) statusLight = lightObject.GetComponent<Renderer>();
    }

    void Start()
    {
        // Sadece Sandbox testi için: HelperManager yokken kendi kendini başlat
        if (initOnStartForTest && testDropPoint != null)
        {
            Init(testDropPoint.position, null);
        }
    }

    // ===== SÖZLEŞME =====

    // Nazife'nin HelperManager'ı doğurduktan hemen sonra çağırır
    public void Init(Vector3 newDropPoint, RobotStorage newStorage)
    {
        dropPoint = newDropPoint;
        storage = newStorage;
        initialized = true;
        state = State.Idle;
        UpdateLight();
    }

    // Nazife'nin F tuşu çağırır
    public void Toggle()
    {
        if (state == State.Off)
        {
            state = State.Idle;                 // tekrar çalış
        }
        else
        {
            ReleaseTarget();                    // gittiğim çöpü bırak
            StopMoving();                       // W11: aynı işi yapan yeni fonksiyon
            state = State.Off;                  // dur
        }
        UpdateLight();
    }

    public bool IsWorking()
    {
        return state != State.Off;
    }

    // Ali'nin saati (HelperManager üzerinden) çağırır: gün özeti açıkken dur
    public void SetPaused(bool value)
    {
        paused = value;
        if (agent.isOnNavMesh) agent.isStopped = value;
    }

    // ===== HER KARE =====

    void Update()
    {
        if (!initialized || paused) return;

        switch (state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.GoingToTrash: UpdateGoingToTrash(); break;
            case State.ReturningToMarket: UpdateReturning(); break;
            case State.Off: break;              // kapalı: hiçbir şey yapma
        }
    }

    private void UpdateIdle()
    {
        // Elimde çöp varsa (kapatılıp açıldıysam) önce onu teslim et
        if (carried != null)
        {
            GoTo(dropPoint);
            state = State.ReturningToMarket;
            return;
        }

        // Her karede değil, yarım saniyede bir ara
        searchTimer -= Time.deltaTime;
        if (searchTimer > 0f) return;
        searchTimer = searchInterval;

        if (GardenTracker.Instance == null) return;
        TrashItem nearest = GardenTracker.Instance.FindNearestFree(transform.position);
        if (nearest == null) return;            // bahçe temiz: bekle
        if (!nearest.TryClaim(this)) return;    // son anda başkası aldı

        target = nearest;
        goingTimer = 0f;                        // W11: sayacı sıfırla
        GoTo(target.transform.position);
        state = State.GoingToTrash;
    }

    private void UpdateGoingToTrash()
    {
        // Çöp yok oldu ya da oyuncu aldı
        if (target == null || !target.CanBePickedUp())
        {
            ReleaseTarget();
            StopMoving();                       // W11: eski yere sürmeye devam etme
            searchTimer = 0f;                   // W11: hemen yeni çöp ara
            state = State.Idle;
            return;
        }

        // Yol hesaplandı ama hedefe tam ulaşmıyor: bu çöp ulaşılamaz
        if (!agent.pathPending && agent.pathStatus != NavMeshPathStatus.PathComplete)
        {
            GiveUp();                           // W11: ortak fonksiyon
            return;
        }

        // Yeterince yakınız: al
        if (FlatDistance(target.transform.position) <= pickupDistance)
        {
            target.OnPickedUp();                // gizlenir, sayaçtan düşer
            carried = target;
            target = null;

            GoTo(dropPoint);
            state = State.ReturningToMarket;
            return;
        }

        // W11: Yolun sonuna vardım ama çöp hâlâ uzakta (ör. duvarın öbür tarafında)
        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
        if (arrived)
        {
            GiveUp();
            return;
        }

        // W11: Çok uzun sürdü (takıldım)
        goingTimer += Time.deltaTime;
        if (goingTimer >= giveUpTime)
        {
            GiveUp();
        }
    }

    private void UpdateReturning()
    {
        if (FlatDistance(dropPoint) > dropDistance) return;

        Deliver();
        state = State.Idle;
    }

    // ===== YARDIMCILAR =====

    // W11: Bu çöpe ulaşamıyorum: işaretle, bırak, başka çöp ara
    private void GiveUp()
    {
        if (target != null) target.MarkUnreachable();
        ReleaseTarget();
        StopMoving();
        searchTimer = 0f;
        state = State.Idle;
    }

    // W11: NavMesh'teki yolu iptal et (robot olduğu yerde durur)
    private void StopMoving()
    {
        if (agent.isOnNavMesh) agent.ResetPath();
    }

    private void Deliver()
    {
        if (carried == null) return;

        int value = carried.GetValue();
        if (storage != null) storage.AddScrap(value);    // Furkan'ın fonksiyonu
        AudioManager.PlayAt("helper_deliver", transform.position, 0.7f);   // SES

        FloatingText.Spawn(transform.position + Vector3.up * 1.2f, "+" + value, new Color(1f, 0.84f, 0.31f));

        carried.OnDelivered();                  // çöp yok olur
        carried = null;
    }

    private void GoTo(Vector3 point)
    {
        if (agent.isOnNavMesh) agent.SetDestination(point);
    }

    private void ReleaseTarget()
    {
        if (target != null) target.ReleaseClaim(this);
        target = null;
    }

    // Yükseklik farkını yok say: sadece yerdeki (X, Z) uzaklık
    private float FlatDistance(Vector3 point)
    {
        Vector3 difference = point - transform.position;
        difference.y = 0f;
        return difference.magnitude;
    }

    private void UpdateLight()
    {
        if (statusLight != null) statusLight.enabled = state != State.Off;
    }

    // ----- TEST: Inspector'da ⋮ menüsünden çağrılır -----
    [ContextMenu("TEST: Toggle")]
    private void DebugToggle() { Toggle(); }
}
