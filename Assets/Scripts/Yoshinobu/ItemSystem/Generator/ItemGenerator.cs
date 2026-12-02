using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ItemTable
{
    public ItemData item;
    [Min(0f)] public float spawnRate; // 出現の重み（確率の比率）
    [Min(1)] public int minAmount;    // 1回のドロップでの最小スタック数
    [Min(1)] public int maxAmount;    // 1回のドロップでの最大スタック数
}

public class ItemGenerator : MonoBehaviour
{
    [Header("コンポーネント参照")]
    [SerializeField] private GameObject itemPrefab;

    [Header("出現設定")]
    [SerializeField] private ItemTable[] spawnItems;
    [Space(10)]
    [Tooltip("生成するアイテムの最小回数（個数）")]
    [SerializeField] private float minItemAmount = 1f;
    [Tooltip("生成するアイテムの最大回数（個数）")]
    [SerializeField] private float maxItemAmount = 1f;
    [Tooltip("1個ずつ生成する際の間隔（秒）。0なら同時に生成")]
    [Min(0f)][SerializeField] private float spawnInterval = 0.1f;
    [Tooltip("生成時の射出速度（ローカル基準で前方に飛ばしたい場合はTransformの向きを考慮）")]
    [SerializeField] private Vector3 spawnShootVelocity;
    [SerializeField] private bool generateOnStart = false;

    private Coroutine _spawnCoroutine;

    private void Start()
    {
        if (generateOnStart)
        {
            TriggerGenerate();
        }
    }

    /// <summary>
    /// UnityEvent（インスペクター）から呼び出す用のメソッド
    /// </summary>
    public void TriggerGenerate()
    {
        if (itemPrefab == null || spawnItems == null || spawnItems.Length == 0)
        {
            Debug.LogWarning("ItemGenerator: itemPrefab または spawnItems が未設定です。");
            return;
        }

        // すでに連続生成中の場合は重複実行を防ぐか、新しく始める
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
        }

        _spawnCoroutine = StartCoroutine(GenerateItemsRoutine());
    }

    /// <summary>
    /// インターバルを挟みながら1個ずつアイテムを生成するコルーチン
    /// </summary>
    private IEnumerator GenerateItemsRoutine()
    {
        int minCount = Mathf.Max(0, Mathf.RoundToInt(minItemAmount));
        int maxCount = Mathf.Max(minCount, Mathf.RoundToInt(maxItemAmount));
        int spawnCount = Random.Range(minCount, maxCount + 1);

        WaitForSeconds wait = spawnInterval > 0f ? new WaitForSeconds(spawnInterval) : null;

        for (int i = 0; i < spawnCount; i++)
        {
            SpawnSingleItem();

            // 最後の1個を出した後は待たずに終了
            if (wait != null && i < spawnCount - 1)
            {
                yield return wait;
            }
        }

        _spawnCoroutine = null;
    }

    /// <summary>
    /// 1回分の抽選と生成・射出処理を行う
    /// </summary>
    public DropItem SpawnSingleItem()
    {
        if (!TryPickRandomTable(out ItemTable selected) || selected.item == null)
        {
            return null;
        }

        // スタック個数の決定
        int minStack = Mathf.Max(1, selected.minAmount);
        int maxStack = Mathf.Max(minStack, selected.maxAmount);
        int stackAmount = Random.Range(minStack, maxStack + 1);

        // プレハブ生成
        GameObject obj = Instantiate(itemPrefab, transform.position, Quaternion.identity);

        // DropItem の初期化
        if (obj.TryGetComponent<DropItem>(out var dropItem))
        {
            dropItem.Initialize(selected.item, stackAmount);
        }
        else
        {
            Debug.LogWarning("ItemGenerator: itemPrefab に DropItem コンポーネントが付いていません。");
        }

        // Rigidbody があれば射出速度を適用（オブジェクトの向きに合わせたローカル速度として変換）
        if (obj.TryGetComponent<Rigidbody>(out var rb) && spawnShootVelocity != Vector3.zero)
        {
            Vector3 worldVelocity = transform.TransformDirection(spawnShootVelocity);
            rb.linearVelocity = worldVelocity;
        }

        return dropItem;
    }

    /// <summary>
    /// spawnRate の比率（重み付け）に基づいてランダムに1件抽選する
    /// </summary>
    private bool TryPickRandomTable(out ItemTable result)
    {
        result = default;
        float totalWeight = 0f;

        for (int i = 0; i < spawnItems.Length; i++)
        {
            if (spawnItems[i].item != null && spawnItems[i].spawnRate > 0f)
            {
                totalWeight += spawnItems[i].spawnRate;
            }
        }

        if (totalWeight <= 0f) return false;

        float randomPoint = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < spawnItems.Length; i++)
        {
            if (spawnItems[i].item == null || spawnItems[i].spawnRate <= 0f) continue;

            currentWeight += spawnItems[i].spawnRate;
            if (randomPoint <= currentWeight)
            {
                result = spawnItems[i];
                return true;
            }
        }

        for (int i = spawnItems.Length - 1; i >= 0; i--)
        {
            if (spawnItems[i].item != null && spawnItems[i].spawnRate > 0f)
            {
                result = spawnItems[i];
                return true;
            }
        }

        return false;
    }
}