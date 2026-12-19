using System.Collections.Generic;
using UnityEngine;

// SAHİBİ: Nazife — yardımcı robotları doğurur ve listesini tutar
public class HelperManager : MonoBehaviour
{
    public static HelperManager Instance;

    [SerializeField] private HelperRobot helperPrefab;   // Prefabs/Helper/Helper
    [SerializeField] private Transform spawnPoint;       // market kapısının önü
    [SerializeField] private Transform dropPoint;        // marketin içi
    [SerializeField] private int maxCount = 3;

    private List<HelperRobot> helpers = new List<HelperRobot>();
    private RobotStorage storage;   // ana robotun deposu: yardımcılar scrap'i buraya getirir
    private bool paused;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        GameObject robot = GameObject.FindWithTag("Player");
        if (robot != null) storage = robot.GetComponent<RobotStorage>();
    }

    public int GetCount() { return helpers.Count; }
    public int GetMaxCount() { return maxCount; }

    // UpgradeShop çağırır: yeni yardımcı doğur
    public bool SpawnHelper()
    {
        if (helperPrefab == null || spawnPoint == null || dropPoint == null)
        {
            Debug.LogWarning("HelperManager: Helper Prefab / Spawn Point / Drop Point slotu boş!");
            return false;
        }
        if (helpers.Count >= maxCount) return false;

        // Yan yana doğsunlar: her yeni yardımcı bir öncekinin 0.8 m sağında
        Vector3 position = spawnPoint.position + spawnPoint.right * (helpers.Count * 0.8f);
        HelperRobot helper = Instantiate(helperPrefab, position, spawnPoint.rotation);

        helper.Init(dropPoint.position, storage);   // Sümeyra'nın fonksiyonu
        helper.SetPaused(paused);                   // gün özeti açıkken alındıysa o da dursun
        helpers.Add(helper);

        Debug.Log("Yardımcı " + helpers.Count + "/" + maxCount + " doğdu");
        return true;
    }

    // Ali'nin saati çağırır: gün özetinde hepsi dursun, yeni günde devam
    public void SetAllPaused(bool value)
    {
        paused = value;
        foreach (HelperRobot helper in helpers)
        {
            if (helper != null) helper.SetPaused(value);
        }
    }

    // ----- TEST: Inspector'da ⋮ menüsünden -----
    [ContextMenu("TEST: Bedava yardımcı doğur")]
    private void DebugSpawn() { SpawnHelper(); }
}
