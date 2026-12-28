using UnityEngine;
using UnityEngine.UI;
using TMPro;

// SAHİBİ: Ali — batarya, Scrap, saat, bahçe, canlar, çekici perdesi
public class HUDController : MonoBehaviour
{
    [Header("Robot (boş bırakılırsa kendisi bulur)")]
    [SerializeField] private RobotBattery battery;
    [SerializeField] private RobotStorage storage;

    [Header("Ekran parçaları")]
    [SerializeField] private Image batteryFill;
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private TMP_Text scrapText;
    [SerializeField] private Animator scrapAnimator;   // W9: ScrapText'teki Animator
    [SerializeField] private TMP_Text chargingText;
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private TMP_Text gardenText;
    [SerializeField] private TMP_Text cleanupText;
    [SerializeField] private Image[] lifeIcons;        // YENİ: Life1, Life2, Life3
    [SerializeField] private Image towOverlay;         // YENİ: siyah perde
    [SerializeField] private TMP_Text towText;         // YENİ: "ROBOT ÇEKİLDİ!"

    [Header("W10: Günlük olay bandı ve yardımcılar")]
    [SerializeField] private Animator bannerAnimator;      // EventBanner'daki Animator
    [SerializeField] private Image bannerBackground;       // EventBanner'ın kendi Image'ı
    [SerializeField] private TMP_Text bannerTitle;         // "Festival Günü"
    [SerializeField] private TMP_Text bannerDescription;   // "2 kat yaya..."
    [SerializeField] private TMP_Text eventText;           // köşede küçük: bugünün olayı
    [SerializeField] private TMP_Text helperText;          // "Yardımcı: 2/3"

    [Header("Renkler")]
    [SerializeField] private Color highColor = new Color(0.24f, 0.86f, 0.52f);
    [SerializeField] private Color midColor = new Color(1f, 0.84f, 0.31f);
    [SerializeField] private Color lowColor = new Color(0.9f, 0.22f, 0.21f);
    [SerializeField] private Color chargeColor = new Color(0.31f, 0.76f, 0.97f);
    [SerializeField] private Color cleanColor = new Color(0.24f, 0.86f, 0.52f);
    [SerializeField] private Color scrapColor = new Color(1f, 0.84f, 0.31f);           // YENİ: normal Scrap (sarı)
    [SerializeField] private Color debtColor = new Color(1f, 0.32f, 0.32f);            // YENİ: borç (kırmızı)
    [SerializeField] private Color lifeOnColor = new Color(0.9f, 0.22f, 0.21f);        // YENİ: dolu can
    [SerializeField] private Color lifeOffColor = new Color(0.25f, 0.25f, 0.25f, 0.6f); // YENİ: gitmiş can

    [Header("Uyarı")]
    [SerializeField] private float warningLevel = 0.25f;
    [SerializeField] private float blinkInterval = 0.3f;

    private DayClock clock;
    private LivesManager livesManager;   // YENİ
    private float timer;
    private bool blinkOn;
    private int lastScrap;               // W9: geçen karedeki Scrap

    void Start()
    {
        if (battery == null || storage == null)
        {
            GameObject robot = GameObject.FindWithTag("Player");
            if (robot != null)
            {
                if (battery == null) battery = robot.GetComponent<RobotBattery>();
                if (storage == null) storage = robot.GetComponent<RobotStorage>();
            }
        }

        clock = FindFirstObjectByType<DayClock>();
        livesManager = FindFirstObjectByType<LivesManager>();

        if (storage != null) lastScrap = storage.GetScrap();   // W9: oyun başında boşuna pop yapmasın

        SetTowOverlay(0f);   // YENİ: başta perde kapalı
    }

    void Update()
    {
        UpdateBattery();
        UpdateScrap();
        UpdateDay();
        UpdateLives();   // YENİ
        UpdateHelpers(); // W10
    }

    // ===== W10 =====
    // DayClock her sabah çağırır: bandı doldur ve kaydır
    public void ShowEventBanner(DayEventData dayEvent)
    {
        if (dayEvent == null) return;
        AudioManager.Play("new_day");   // SES

        if (bannerTitle != null) bannerTitle.text = dayEvent.GetDisplayName();
        if (bannerDescription != null) bannerDescription.text = dayEvent.GetDescription();

        if (bannerBackground != null)
        {
            Color c = dayEvent.GetColor();
            c.a = 0.9f;   // hafif saydam
            bannerBackground.color = c;
        }

        if (eventText != null) eventText.text = dayEvent.GetDisplayName();
        if (bannerAnimator != null) bannerAnimator.SetTrigger("Show");
    }

    private void UpdateHelpers()
    {
        if (helperText == null) return;

        HelperManager manager = HelperManager.Instance;
        if (manager == null || manager.GetCount() == 0)
        {
            helperText.text = "";   // hiç yardımcı yoksa gösterme
            return;
        }

        helperText.text = "Yardımcı: " + manager.GetCount() + "/" + manager.GetMaxCount();
    }

    [ContextMenu("TEST: Olay bandını göster")]
    private void DebugBanner()
    {
        if (bannerTitle != null) bannerTitle.text = "Festival Günü";
        if (bannerDescription != null) bannerDescription.text = "Yollar kalabalık: 2 kat yaya!";
        if (bannerAnimator != null) bannerAnimator.SetTrigger("Show");
    }

    // ----- YENİ: canlar -----
    private void UpdateLives()
    {
        if (livesManager == null || lifeIcons == null) return;

        int lives = livesManager.GetLives();
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] == null) continue;
            lifeIcons[i].color = (i < lives) ? lifeOnColor : lifeOffColor;
        }
    }

    // ----- YENİ: LivesManager çağırır (0 = görünmez, 1 = tam karanlık) -----
    public void SetTowOverlay(float amount)
    {
        if (towOverlay != null)
        {
            Color c = towOverlay.color;
            c.a = amount * 0.85f;   // tam siyah değil, oyun hafifçe arkadan görünsün
            towOverlay.color = c;
        }
        if (towText != null)
        {
            Color c = towText.color;
            c.a = amount;
            towText.color = c;
        }
    }

    private void UpdateScrap()
    {
        if (storage == null || scrapText == null) return;

        int scrap = storage.GetScrap();
        scrapText.text = "Scrap: " + scrap;
        scrapText.color = (scrap < 0) ? debtColor : scrapColor;   // YENİ: borçtaysa kırmızı

        if (scrap != lastScrap)   // W9: Scrap değişti mi? (teslim +, satın alma −, ceza −)
        {
            if (scrapAnimator != null) scrapAnimator.SetTrigger("Pop");
            lastScrap = scrap;
        }
    }

    // ----- Aşağısı 2. aşamayla aynı -----
    private void UpdateDay()
    {
        if (clockText != null)
        {
            if (clock != null) clockText.text = "Gün " + clock.GetDay() + " · " + clock.GetTimeText();
            else clockText.text = "";
        }

        if (gardenText != null)
        {
            int count = 0;
            if (GardenTracker.Instance != null) count = GardenTracker.Instance.GetCount();
            gardenText.text = "Bahçede: " + count + " çöp";
            gardenText.color = (count == 0) ? cleanColor : Color.white;
        }

        if (cleanupText != null)
        {
            bool show = clock != null && clock.IsCleanupTime();
            cleanupText.gameObject.SetActive(show);
            if (show)
            {
                Color c = cleanupText.color;
                c.a = 0.55f + Mathf.Sin(Time.time * 5f) * 0.45f;
                cleanupText.color = c;
            }
        }
    }

    private void UpdateBattery()
    {
        if (battery == null || batteryFill == null) return;

        float percent = battery.GetPercent();
        batteryFill.fillAmount = percent;

        if (batteryText != null)
        {
            int current = Mathf.CeilToInt(battery.GetCurrent());
            int max = Mathf.RoundToInt(battery.GetMax());
            batteryText.text = current + " / " + max;
        }

        bool isCharging = battery.IsCharging();
        if (chargingText != null) chargingText.gameObject.SetActive(isCharging);

        if (isCharging)
        {
            float pulse = 0.85f + Mathf.Sin(Time.time * 6f) * 0.15f;
            batteryFill.color = chargeColor * pulse;
            timer = 0f;
            blinkOn = false;
            return;
        }

        if (battery.IsEmpty())
        {
            batteryFill.color = lowColor;
            return;
        }

        if (percent >= 0.5f)
        {
            batteryFill.color = highColor;
            timer = 0f;
            blinkOn = false;
            return;
        }

        if (percent >= warningLevel)
        {
            batteryFill.color = midColor;
            timer = 0f;
            blinkOn = false;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= blinkInterval)
        {
            timer = 0f;
            blinkOn = !blinkOn;
        }

        if (blinkOn) batteryFill.color = lowColor;
        else batteryFill.color = lowColor * 0.4f;
    }
}