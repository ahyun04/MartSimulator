
using UnityEngine;
using TMPro;
using System.Text;

public class RankingUI : MonoBehaviour
{
    [Header("랭킹 UI")]
    public GameObject rankingPanel;
    public TextMeshProUGUI rankingText;

    [Header("표시 설정")]
    public int maxRankingCount = 10;

    void Start()
    {
        if (rankingPanel != null)
            rankingPanel.SetActive(false);
    }

    public void OpenRanking()
    {
        rankingPanel.SetActive(true);
        UpdateRanking();
    }

    public void CloseRanking()
    {
        rankingPanel.SetActive(false);
    }

    public void UpdateRanking()
    {
        if (RankingManager.Instance == null || rankingText == null)
            return;

        var rankings = RankingManager.Instance.GetRanking();

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("       RANKING");
        sb.AppendLine("----------------------------");

        if (rankings.Count == 0)
        {
            sb.AppendLine("아직 등록된 랭킹이 없습니다.");
        }
        else
        {
            int count = Mathf.Min(maxRankingCount, rankings.Count);

            for (int i = 0; i < count; i++)
            {
                var data = rankings[i];

                sb.AppendLine(
                    $"{i + 1}위   {data.playerName}   ₩{data.money:N0}"
                );
            }
        }

        rankingText.text = sb.ToString();
    }
}
