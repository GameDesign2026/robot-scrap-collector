using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.Rendering; // W11: ShadowCastingMode için

// SAHİBİ: Hamza — FPS ve üçüncü şahıs kamera arasında geçiş
public class CameraRig : MonoBehaviour
{
    [SerializeField] private CinemachineCamera fpsCamera;   // robotun gözünden
    [SerializeField] private CinemachineCamera tpsCamera;   // robotun arkasından
    [SerializeField] private bool startInFirstPerson = true;

    private InputAction toggleAction;   // V tuşu
    private bool firstPerson;
    private Renderer[] robotParts;      // W11: robotun görünen parçaları (Visual'ın altı)

    void Start()
    {
        // Robotu "Player" tag'i ile bul, kameraların takip edeceği noktayı ver
        GameObject robot = GameObject.FindWithTag("Player");
        if (robot != null)
        {
            Transform pivot = robot.transform.Find("CameraPivot");
            if (pivot == null) pivot = robot.transform;   // bulunamazsa robotun kendisi

            fpsCamera.Follow = pivot;
            tpsCamera.Follow = pivot;

            // W11: robotun gövdesini, başını, gözünü, paletlerini bul
            Transform visual = robot.transform.Find("Visual");
            if (visual != null) robotParts = visual.GetComponentsInChildren<Renderer>();
        }
        else
        {
            Debug.LogWarning("CameraRig: sahnede Player tag'li robot yok");
        }

        toggleAction = InputSystem.actions.FindAction("CameraToggle");
        SetMode(startInFirstPerson);
    }

    void Update()
    {
        // V'ye basıldıysa modu değiştir
        if (toggleAction != null && toggleAction.WasPressedThisFrame())
        {
            SetMode(!firstPerson);
        }
    }

    private void SetMode(bool useFirstPerson)
    {
        firstPerson = useFirstPerson;

        // Hocanın CameraZone kuralı: açık olan sanal kamera kazanır
        fpsCamera.gameObject.SetActive(useFirstPerson);
        tpsCamera.gameObject.SetActive(!useFirstPerson);

        HideRobotParts(useFirstPerson); // W11
    }

    // W11: FPS'te robotun kendi parçaları kameraya girmesin ama gölgesi yerde kalsın
    private void HideRobotParts(bool hide)
    {
        if (robotParts == null) return;

        foreach (Renderer part in robotParts)
        {
            part.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        }
    }

    // Şu an FPS'te miyiz? (ileride başka script'ler sorabilir)
    public bool IsFirstPerson()
    {
        return firstPerson;
    }
}