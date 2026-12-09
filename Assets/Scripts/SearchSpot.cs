
using System.Collections.Generic;
using UnityEngine;

public class SearchSpot : MonoBehaviour
{
    [Header("아이템 프리팹 리스트")]
    public List<GameObject> itemPrefabs = new List<GameObject>();

    // 등록된 아이템 중 랜덤으로 하나 선택
    public GameObject GetRandomItem()
    {
        List<GameObject> validItems = new List<GameObject>();

        foreach (GameObject item in itemPrefabs)
        {
            if (item != null)
                validItems.Add(item);
        }

        if (validItems.Count == 0)
        {
            Debug.LogWarning("등록된 아이템 프리팹이 없습니다.");
            return null;
        }

        int randomIndex = Random.Range(0, validItems.Count);

        return validItems[randomIndex];
    }
}
