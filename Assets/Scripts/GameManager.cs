
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("카운트다운 설정")]
    public TextMeshProUGUI countdownText;
    public int countdownTime = 5;

    [Header("게임 시간 설정")]
    public float gameTime = 120f;
    public TextMeshProUGUI timerText;

    [Header("결과 화면")]
    public GameObject resultPanel;
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI finalMoneyText;

    private float remainingTime;
    private bool gameStarted;
    private bool gameEnded;

    void Start()
    {
        Time.timeScale = 1f;

        remainingTime = gameTime;

        if (resultPanel != null)
            resultPanel.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        for (int i = countdownTime; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }

        countdownText.text = "START!";

        yield return new WaitForSecondsRealtime(1f);

        countdownText.gameObject.SetActive(false);

        if (timerText != null)
            timerText.gameObject.SetActive(true);

        gameStarted = true;
        UpdateTimerUI();
    }

    void Update()
    {
        if (!gameStarted || gameEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            EndGame();
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}",
            minutes, seconds);
    }

    void EndGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        gameStarted = false;

        // 최종 매출 가져오기
        int finalMoney = PlayerWallet.Instance != null
            ? PlayerWallet.Instance.money
            : 0;

        // 랭킹 저장
        if (RankingManager.Instance != null)
        {
            RankingManager.Instance.AddRanking(
                PlayerData.PlayerName,
                finalMoney
            );
        }

        // 게임 일시정지
        Time.timeScale = 0f;

        // 결과 화면 표시
        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (playerNameText != null)
            playerNameText.text = PlayerData.PlayerName;

        if (finalMoneyText != null)
            finalMoneyText.text = "최종 금액: ₩" +
                finalMoney.ToString("N0");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // 메인 화면으로 돌아가기
    public void ReturnToMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }
}
