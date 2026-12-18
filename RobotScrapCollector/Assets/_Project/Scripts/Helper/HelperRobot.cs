using UnityEngine;
// SAHİBİ: Sümeyra — yardımcı robotun beyni
// İSKELET: Hamza açtı. Fonksiyon adlarını DEĞİŞTİRMEYİN, içini Sümeyra dolduracak.
public class HelperRobot : MonoBehaviour
{
    // Nazife'nin HelperManager'ı robotu doğurduktan hemen sonra çağırır
    public void Init(Vector3 dropPoint, RobotStorage storage) { }
    // Nazife'nin F tuşu çağırır: çalışıyorsa durdur, duruyorsa çalıştır
    public void Toggle() { }
    // Şu an çalışıyor mu?
    public bool IsWorking() { return true; }
    // Ali'nin saati (HelperManager üzerinden) çağırır: gün özeti açıkken dur
    public void SetPaused(bool paused) { }
}