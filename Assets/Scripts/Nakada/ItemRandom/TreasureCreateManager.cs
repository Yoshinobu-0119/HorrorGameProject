using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TreasureData
{
    public ETreasureType treasureType;
    public GameObject refab;
    public int count;
}

public class TreasureCreateManager : MonoBehaviour
{
    [SerializeField,Header("アイテム一覧")] 
    private List<TreasureData> treasureDataList = new List<TreasureData>();

    public void TreasureCreate()
    {
        //ダンジョン再生成時に宝箱の生成数をリセット
        //treasureCount = defaultTreasureCount;

        //マーカーを全取得
        var markerTypes = new Dictionary<ETreasureType, List<Transform>>();
        List<Transform> allMarkers = new List<Transform>();

        foreach (TreasureMarker marker in FindObjectsByType<TreasureMarker>
            (FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (!markerTypes.ContainsKey(marker.treasureType))
            {
                markerTypes[marker.treasureType] = new List<Transform>();
            }
            markerTypes[marker.treasureType].Add(marker.transform);
            allMarkers.Add(marker.transform);
        }
        //最後全削除時に使うためのコピー
        List<Transform> treasureMarkersCopy = new List<Transform>(allMarkers);

        //宝箱の生成数をマーカーの数に制限
        //if (treasureCount > treasureMarkers.Count)
        //{
        //    treasureCount = treasureMarkers.Count;
        //}

        //マーカーの位置に宝箱を生成
        for(int i = 0; i < treasureDataList.Count; i++)
        {
            TreasureData treasureData = treasureDataList[i];
            if (markerTypes.TryGetValue(treasureData.treasureType, out List<Transform> markers))
            {
                int countToCreate = Mathf.Min(treasureData.count, markers.Count);
                for (int j = 0; j < countToCreate; j++)
                {
                    //ランダムなマーカーを選択
                    int randomIndex = Random.Range(0, markers.Count);
                    Transform randomMarker = markers[randomIndex];
                    //宝箱を生成
                    Instantiate(treasureData.refab,
                        randomMarker.position, randomMarker.rotation,
                        this.gameObject.transform);
                    //生成したマーカーをリストから削除して、同じ場所に複数生成されないようにする
                    markers.RemoveAt(randomIndex);
                }
            }
        }

        //for (int i = 0; i < treasureCount; i++)
        //{
        //    //ランダムなマーカーを選択
        //    int randomIndex = Random.Range(0, treasureMarkers.Count);
        //    Transform randomMarker = treasureMarkers[randomIndex];
        //    //宝箱を生成
        //    Instantiate(treasurePrefab,
        //        randomMarker.position, randomMarker.rotation,
        //        this.gameObject.transform);
        //    //生成したマーカーをリストから削除して、同じ場所に複数生成されないようにする
        //    treasureMarkers.RemoveAt(randomIndex);
        //}

        //生成後にマーカーを消す
        foreach (Transform marker in treasureMarkersCopy)
        {
            Destroy(marker.gameObject);
        }
    }

    public void ResetTreasures()
    {
        //子オブジェクトをすべて削除
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
