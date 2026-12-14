using UnityEngine;
using UnityEngine.UI;

// SAHÝBÝ: Furkan — sopa sallanýrken ekipman kutusu sarý yanar ve büyür
public class EquipmentSlotUI : MonoBehaviour
{
    [SerializeField] private Image frame;   // renk deðiþtirecek kutu (Slot)
    [SerializeField] private Color idleColor = new Color(0f, 0f, 0f, 0.47f);       // normal: yarý saydam siyah
    [SerializeField] private Color activeColor = new Color(1f, 0.84f, 0.31f, 0.9f); // sallarken: sarý
    [SerializeField] private Animator slotAnimator;   // YENÝ: Slot'taki Animator

    private BatController bat;   // Sümeyra'nýn sopasý

    void Start()
    {
        // Sahnedeki sopayý bul (robotun üzerinde olacak)
        bat = FindFirstObjectByType<BatController>();
    }

    void Update()
    {
        if (frame == null) return;

        bool swinging = bat != null && bat.IsSwinging();

        if (swinging)
        {
            frame.color = activeColor;
        }
        else
        {
            frame.color = idleColor;
        }

        if (slotAnimator != null) slotAnimator.SetBool("Swinging", swinging);   // YENÝ
    }
}