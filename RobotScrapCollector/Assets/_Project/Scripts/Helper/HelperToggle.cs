using UnityEngine;
using UnityEngine.InputSystem;

// SAHİBİ: Nazife — robot bir yardımcıya bakıp F'ye basınca onu aç/kapa
public class HelperToggle : MonoBehaviour
{
    [SerializeField] private float range = 3f;   // en fazla kaç metre uzaktaki yardımcı

    private Transform rayOrigin;        // ışının çıktığı yer: robotun gözü (CameraPivot)
    private InputAction toggleAction;   // F

    void Awake()
    {
        rayOrigin = transform.Find("CameraPivot");
    }

    void Start()
    {
        toggleAction = InputSystem.actions.FindAction("ToggleHelper");
    }

    void Update()
    {
        if (toggleAction == null || !toggleAction.WasPressedThisFrame()) return;

        HelperRobot helper = FindLookedAtHelper();
        if (helper == null) return;

        helper.Toggle();   // Sümeyra'nın fonksiyonu
        string text = helper.IsWorking() ? "ÇALIŞIYOR" : "DURDU";
        FloatingText.Spawn(helper.transform.position + Vector3.up * 1.2f, text, Color.white);
    }

    // Robotun baktığı yöne ışın at; çarptığı şey bir yardımcıysa onu döndür
    private HelperRobot FindLookedAtHelper()
    {
        if (rayOrigin == null) return null;

        RaycastHit hit;
        bool hitSomething = Physics.Raycast(rayOrigin.position, rayOrigin.forward, out hit,
                                            range, ~0, QueryTriggerInteraction.Ignore);
        if (!hitSomething) return null;
        return hit.collider.GetComponentInParent<HelperRobot>();
    }
}
