using System.Collections.Generic;
using UnityEngine;

public class TreasureCreateManager : MonoBehaviour
{
    [SerializeField] private GameObject treasurePrefab;
    [Header("生成数")]
    [SerializeField] private int treasureCount=10;
    private int defaultTreasureCount;

    void Awake()
    {
        defaultTreasureCount = treasureCount;
    }

    public void TreasureCreate()
    {
        //ダンジョン再生成時に宝箱の生成数をリセット
        treasureCount = defaultTreasureCount;

        //マーカーを取得
        List<Transform> treasureMarkers = new List<Transform>();

        foreach (TreasureMarker marker in FindObjectsByType<TreasureMarker>
            (FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            treasureMarkers.Add(marker.transform);
        }

        //最後削除時に使うためのコピー
        List<Transform> treasureMarkersCopy = new List<Transform>(treasureMarkers);

        //宝箱の生成数をマーカーの数に制限
        if (treasureCount > treasureMarkers.Count)
        {
            treasureCount = treasureMarkers.Count;
        }

        //マーカーの位置に宝箱を生成
        for (int i = 0; i < treasureCount; i++)
        {
            //ランダムなマーカーを選択
            int randomIndex = Random.Range(0, treasureMarkers.Count);
            Transform randomMarker = treasureMarkers[randomIndex];
            //宝箱を生成
            Instantiate(treasurePrefab,
                randomMarker.position, randomMarker.rotation, 
                this.gameObject.transform);
            //生成したマーカーをリストから削除して、同じ場所に複数生成されないようにする
            treasureMarkers.RemoveAt(randomIndex);
        }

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
