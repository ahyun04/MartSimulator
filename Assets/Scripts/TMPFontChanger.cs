
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TMPFontChanger : MonoBehaviour
{
    [Header("전체 텍스트에 적용할 폰트")]
    public TMP_FontAsset newFont;

    private static TMPFontChanger instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        ChangeAllFonts();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ChangeAllFonts();
    }

    public void ChangeAllFonts()
    {
        if (newFont == null)
        {
            Debug.LogWarning("적용할 폰트가 등록되지 않았습니다.");
            return;
        }

        TMP_Text[] allTexts =
            FindObjectsByType<TMP_Text>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (TMP_Text text in allTexts)
        {
            text.font = newFont;
        }

        Debug.Log("전체 텍스트 폰트 변경 완료: " + allTexts.Length + "개");
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }
}
