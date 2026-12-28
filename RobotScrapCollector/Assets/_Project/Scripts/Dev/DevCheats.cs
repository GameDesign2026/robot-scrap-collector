using UnityEngine;
using UnityEngine.InputSystem;

// SAHİBİ: Hamza — sunumda test için hile tuşu (0: +1000 Scrap)
public class DevCheats : MonoBehaviour
{
    // Oyun açılınca kendini oluşturur, sahneye eklemeye gerek yok
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("DevCheats");
        DontDestroyOnLoad(go);
        go.AddComponent<DevCheats>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.digit0Key.wasPressedThisFrame) return;

        // Robotun deposunu bul ve Furkan'ın AddScrap fonksiyonuyla para ekle
        RobotStorage storage = FindAnyObjectByType<RobotStorage>();
        if (storage != null) storage.AddScrap(1000);
    }
}
