using UnityEngine;

// SAHİBİ: Nazife — çamur ve yağ bölgeleri
public class SurfaceZone : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 0.5f;   // çamur 0.5, yağ 1.5
    [SerializeField] private float grip = 1f;                // çamur 1, yağ 0.15 (küçük = kaygan)

    // ===== W10: YAĞMURDA ÇAMUR BÜYÜR =====

    private Vector3 baseScale;
    private float appliedScale = 1f;

    void Awake()
    {
        baseScale = transform.localScale;   // oyun başındaki boyut
    }

    void Update()
    {
        if (speedMultiplier >= 1f) return;               // sadece yavaşlatan zemin (çamur) büyür, yağ değil
        if (DayEventManager.Instance == null) return;    // olay sistemi yoksa dokunma

        DayEventData e = DayEventManager.Instance.GetCurrent();
        float wanted = e != null ? e.GetMudScale() : 1f;
        if (Mathf.Approximately(wanted, appliedScale)) return;   // zaten bu boyutta
        SetScale(wanted);
    }

    private void SetScale(float scale)
    {
        appliedScale = scale;
        transform.localScale = new Vector3(baseScale.x * scale, baseScale.y, baseScale.z * scale);
    }

    [ContextMenu("TEST: Yağmur boyutu (1.6)")]
    private void DebugRain() { SetScale(1.6f); }

    [ContextMenu("TEST: Normal boyut")]
    private void DebugNormal() { SetScale(1f); }

    // Robot bölgeye GİRDİĞİNDE
    void OnTriggerEnter(Collider other)
    {
        RobotSpeed speed = other.GetComponent<RobotSpeed>();
        if (speed == null) return;

        speed.SetSurface(speedMultiplier);
        speed.SetGrip(grip);
        Debug.Log(name + ": speed x" + speedMultiplier + " · grip " + grip);
    }

    // Robot bölgeden ÇIKTIĞINDA
    void OnTriggerExit(Collider other)
    {
        RobotSpeed speed = other.GetComponent<RobotSpeed>();
        if (speed == null) return;

        speed.ResetSurface();   // hem hız hem grip normale döner
        Debug.Log(name + ": back to normal");
    }
}
