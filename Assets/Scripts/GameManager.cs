
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("게임 시간 설정")]
    public float gameTime = 120f;
    public TextMeshProUGUI timerText;

    [Header("시작 안내 문구")]
    public TextMeshProUGUI guideText;
    public string guideMessage = "쓰레기통을 뒤져 파란 진열대에 진열해보세요!";
    public float guideDuration = 6f;

    [Header("종료 카운트다운")]
    public TextMeshProUGUI countdownText;

    [Header("결과 화면")]
    public GameObject resultPanel;
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI finalMoneyText;

    [Header("랭킹 화면")]
    public GameObject rankingPanel;
    public RankingUI rankingUI;

    private float remainingTime;
    private bool gameEnded;

    void Start()
    {
        if (rankingPanel != null)
            rankingPanel.SetActive(false);
        Time.timeScale = 1f;

        remainingTime = gameTime;

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        if (guideText != null)
        {
            guideText.text = guideMessage;
            guideText.gameObject.SetActive(true);
            StartCoroutine(HideGuideText());
        }

        UpdateTimerUI();
    }

    void Update()
    {
        if (gameEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 5f && remainingTime > 0f)
        {
            UpdateCountdownUI();
        }

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateTimerUI();
    }

    IEnumerator HideGuideText()
    {
        yield return new WaitForSeconds(guideDuration);

        if (guideText != null)
            guideText.gameObject.SetActive(false);
    }

    void UpdateCountdownUI()
    {
        if (countdownText == null)
            return;

        countdownText.gameObject.SetActive(true);

        int seconds = Mathf.CeilToInt(remainingTime);
        countdownText.text = seconds.ToString();
    }

    void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        int finalMoney = PlayerWallet.Instance != null
            ? PlayerWallet.Instance.money : 0;

        if (RankingManager.Instance != null)
            RankingManager.Instance.AddRanking(PlayerData.PlayerName, finalMoney);

        Time.timeScale = 0f;

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (playerNameText != null)
            playerNameText.text = PlayerData.PlayerName;

        if (finalMoneyText != null)
            finalMoneyText.text = "최종 금액: ₩" + finalMoney.ToString("N0");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }

    public void ShowRanking()
    {
        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (rankingPanel != null)
            rankingPanel.SetActive(true);

        if (rankingUI != null)
            rankingUI.UpdateRanking();
    }
}
