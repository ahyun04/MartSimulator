
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("이름 입력 UI")]
    public GameObject nameInputPanel;
    public TMP_InputField nameInputField;

    [Header("버튼")]
    public Button gameStartButton;
    public Button confirmButton;

    [Header("씬 설정")]
    public string gameSceneName = "GameScene";

    void Start()
    {
        // 이름 입력창 숨기기
        if (nameInputPanel != null)
            nameInputPanel.SetActive(false);

        // 버튼 이벤트 연결
        gameStartButton.onClick.AddListener(OpenNamePanel);
        confirmButton.onClick.AddListener(StartGame);
    }

    // 게임 시작 버튼
    public void OpenNamePanel()
    {
        nameInputPanel.SetActive(true);

        nameInputField.text = "";
        nameInputField.ActivateInputField();
    }


    // 게임 종료 버튼
    public void QuitGame()
    {
        Debug.Log("게임 종료");

        Application.Quit();
    }


    // 이름 입력 완료
    public void StartGame()
    {
        string inputName = nameInputField.text.Trim();

        // 빈 이름 방지
        if (string.IsNullOrEmpty(inputName))
        {
            inputName = "Player";
        }

        // 중복 이름 검사
        string uniqueName =
            RankingManager.Instance.GetUniqueName(inputName);

        // 플레이어 이름 저장
        PlayerData.PlayerName = uniqueName;

        Debug.Log("최종 플레이어 이름: " + uniqueName);

        // 게임 씬 이동
        SceneManager.LoadScene(gameSceneName);
    }
}
