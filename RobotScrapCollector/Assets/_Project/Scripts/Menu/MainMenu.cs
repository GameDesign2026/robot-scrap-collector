using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// SAHİBİ: Hamza — ana menü: Başla ve Çıkış
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string gameSceneName = "Main";

    void Start()
    {
        // Oyundan geri dönülünce: imleç görünsün, zaman aksın
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Müzik lisansı isim vermeyi istiyor: ana menünün sol üstünde küçük yazı
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        style.normal.textColor = new Color(1f, 1f, 1f, 0.75f);
        GUI.Label(new Rect(10, 8, 700, 20), "Müzik: \"Voxel Revolution\" Kevin MacLeod (incompetech.com), CC BY 4.0", style);
        GUI.Label(new Rect(10, 26, 700, 20), "Sesler ve modeller: Kenney.nl, Quaternius (CC0)", style);
    }

    private void QuitGame()
    {
        Debug.Log("Çıkış");   // editörde Quit çalışmaz, en azından görelim
        Application.Quit();
    }
}