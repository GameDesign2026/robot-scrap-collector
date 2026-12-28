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

    // Müzik lisansı isim vermeyi istiyor: ana menünün sol altında küçük yazı
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        style.normal.textColor = new Color(1f, 1f, 1f, 0.7f);
        string credits = "Müzik: \"Voxel Revolution\" Kevin MacLeod (incompetech.com), CC BY 4.0 · Sesler ve modeller: Kenney.nl (CC0)";
        GUI.Label(new Rect(10, Screen.height - 28, 1000, 24), credits, style);
    }

    private void QuitGame()
    {
        Debug.Log("Çıkış");   // editörde Quit çalışmaz, en azından görelim
        Application.Quit();
    }
}