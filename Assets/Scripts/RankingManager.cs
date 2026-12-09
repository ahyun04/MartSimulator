
using System;
using System.Collections.Generic;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance { get; private set; }

    private const string RankingKey = "MarketRanking";

    [Serializable]
    public class RankingData
    {
        public string playerName;
        public int money;
    }

    [Serializable]
    public class RankingList
    {
        public List<RankingData> records = new List<RankingData>();
    }

    private RankingList rankingList = new RankingList();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadRanking();
    }

    // 랭킹 기록 불러오기
    public void LoadRanking()
    {
        string json = PlayerPrefs.GetString(RankingKey, "");

        if (!string.IsNullOrEmpty(json))
        {
            rankingList = JsonUtility.FromJson<RankingList>(json);

            if (rankingList == null)
                rankingList = new RankingList();
        }
    }

    // 랭킹 기록 저장
    void SaveRanking()
    {
        string json = JsonUtility.ToJson(rankingList);

        PlayerPrefs.SetString(RankingKey, json);
        PlayerPrefs.Save();
    }

    // 이름 중복 검사 및 새로운 이름 생성
    public string GetUniqueName(string inputName)
    {
        inputName = inputName.Trim();

        if (string.IsNullOrEmpty(inputName))
            inputName = "Player";

        string newName = inputName;
        int number = 1;

        while (IsNameUsed(newName))
        {
            newName = inputName + "_" + number;
            number++;
        }

        return newName;
    }

    bool IsNameUsed(string name)
    {
        foreach (RankingData data in rankingList.records)
        {
            if (data.playerName == name)
                return true;
        }

        return false;
    }

    // 게임 종료 시 기록 등록
    public void AddRanking(string playerName, int money)
    {
        RankingData newData = new RankingData();

        newData.playerName = playerName;
        newData.money = money;

        rankingList.records.Add(newData);

        // 획득 금액 내림차순 정렬
        rankingList.records.Sort((a, b) =>
            b.money.CompareTo(a.money));

        SaveRanking();

        Debug.Log("랭킹 저장 완료: " +
                  playerName + " / " + money + "원");
    }

    // 전체 랭킹 가져오기
    public List<RankingData> GetRanking()
    {
        rankingList.records.Sort((a, b) =>
            b.money.CompareTo(a.money));

        return rankingList.records;
    }
}
