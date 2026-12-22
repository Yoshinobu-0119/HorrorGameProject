using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("コンポーネント参照")]
    [SerializeField] private PlayerDateManager p_date;
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private PlayerController playerController; // 選択スロット取得用
    [SerializeField] private Transform attackOrigin; // カメラや銃口の位置
    [SerializeField] private AudioSource audioSource;
    public Transform AttackOrigin => attackOrigin;


    [Header("インタラクト設定")]
    [SerializeField] private float interactRange = 3.0f; // アイテムを拾える距離
    [SerializeField] private LayerMask interactLayer = ~0;

    [Header("アイテムドロップ設定")]
    [SerializeField] private DropItem dropItemPrefab; // 生成するDropItemのPrefab
    [SerializeField] private float dropForwardOffset = 1.0f; // プレイヤーのどれくらい前に生成するか
    [SerializeField] private float dropThrowForce = 4.0f; // 前方に軽く放り投げる力
    [SerializeField] private float holdDurationToDropAll = 0.5f; // 全ドロップになる長押し時間（秒）

    [Header("スタミナ関連のパラメーター")]
    public float CurrentStamina => p_date != null ? p_date.currentStamina : 0f;
    public float MaxStamina => p_date != null ? p_date.maxStamina : 0f;

    private readonly Dictionary<ItemData, float> _nextUseTimeMap = new();

    private bool _isHoldingDrop;
    private float _dropHoldTimer;
    private bool _droppedAllThisHold;

    public InventorySystem Inventory => inventory;

    private void Awake()
    {
        if (p_date == null) p_date = GetComponent<PlayerDateManager>();
        if (inventory == null) inventory = GetComponent<InventorySystem>();
        if (playerController == null) playerController = GetComponent<PlayerController>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        // 前のシーンから引き継いだデータがあれば復元
        if (GameSessionData.Instance != null && GameSessionData.Instance.HasSavedData)
        {
            LoadFromSession();
        }
    }

    private void OnDestroy()
    {
        // シーン移動などでPlayerが破棄される前に現在の状態を保存
        SaveToSession();
    }

    private void Update()
    {
        // 長押し判定：規定時間に達した瞬間に全ドロップを実行（指を離す前でも反応する）
        if (_isHoldingDrop && !_droppedAllThisHold)
        {
            _dropHoldTimer += Time.deltaTime;
            if (_dropHoldTimer >= holdDurationToDropAll)
            {
                _droppedAllThisHold = true;
                DropSelectedSlotItem(dropAll: true);
            }
        }
    }

    // 特定スロットのアイテムを使用
    public void UseItem(int slotIndex)
    {
        ItemInstance item = inventory.GetItem(slotIndex);
        if (item == null || item.data == null) return;

        // ★追加：使用間隔（executeDuration）のクールダウン判定
        if (_nextUseTimeMap.TryGetValue(item.data, out float nextAvailableTime))
        {
            if (Time.time < nextAvailableTime)
            {
                // まだクールダウン中のため使用しない
                return;
            }
        }

        bool anyActionSucceeded = false;

        foreach (var action in item.data.actions)
        {
            bool success = action.Execute(this, item);
            if (success)
            {
                anyActionSucceeded = true;
            }
        }

        if (anyActionSucceeded)
        {
            // ★追加：アクションが成功したら次回使用可能時刻を更新
            if (item.data.executeDuration > 0f)
            {
                _nextUseTimeMap[item.data] = Time.time + item.data.executeDuration;
            }

            // 効果音の再生
            if (item.data.useSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(item.data.useSound);
            }

            // 個数消費処理（1個のみのアイテムでも消費されるよう maxStackSize の制限を外す場合はここを調整）
            if (item.data.reduceAmountOnUse)
            {
                inventory.RemoveItem(slotIndex, 1);
            }
        }
    }

    /// <summary>
    /// InputSystem の "Interact" アクションから自動呼び出しされるコールバック
    /// </summary>
    public void OnInteract(InputValue value)
    {
        if (!value.isPressed) return;

        // PlayerController側の選択スロットを取得（なければ0）
        int slotIndex = playerController != null ? playerController.SelectedSlotIndex : 0;

        // 視点（attackOrigin）から前方にRaycastを飛ばす
        Ray ray = new Ray(attackOrigin.position, attackOrigin.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactLayer))
        {
            if (hit.collider.TryGetComponent<DropItem>(out var dropItem))
            {
                // 視線の先にDropItemがあれば回収（または手持ちと入れ替え）を実行
                dropItem.OnInteract(this, slotIndex);
            }
        }
        Debug.DrawRay(ray.origin, ray.direction * interactRange, Color.red, 3f);
    }

    /// <summary>
    /// 指定したアイテムデータ・個数をプレイヤーの前方にドロップする（UI操作用）
    /// </summary>
    public void DropItemDirect(ItemData itemData, int amount)
    {
        if (itemData == null || amount <= 0) return;
        SpawnDropItem(itemData, amount);
    }

    /// <summary>
    /// InputSystem の "ItemDrop" アクションから呼び出されるコールバック
    /// ※InputActions側で Press Interaction (Press And Release) を設定してください
    /// </summary>
    public void OnItemDrop(InputValue value)
    {
        if (playerController != null && playerController.IsInventoryOpen) return;
        if (value.isPressed)
        {
            // 押し始めた瞬間
            _isHoldingDrop = true;
            _dropHoldTimer = 0f;
            _droppedAllThisHold = false;
        }
        else
        {
            // ボタンを離した瞬間
            if (_isHoldingDrop && !_droppedAllThisHold)
            {
                // 長押し時間に達する前に離したので「単押し（1個ドロップ）」
                DropSelectedSlotItem(dropAll: false);
            }
            _isHoldingDrop = false;
            _dropHoldTimer = 0f;
        }
    }

    /// <summary>
    /// 現在選択中のスロットのアイテムをドロップする
    /// </summary>
    private void DropSelectedSlotItem(bool dropAll)
    {
        int slotIndex = playerController != null ? playerController.SelectedSlotIndex : 0;
        ItemInstance item = inventory.GetItem(slotIndex);

        if (item == null || item.data == null) return;

        // ★1. インベントリから削除する前に、データと個数を変数に控えておく
        ItemData targetData = item.data;
        int currentAmount = item.amount; // ※個数の変数名が count や stack の場合は変更してください
        if (currentAmount <= 0) return;

        int dropCount = dropAll ? currentAmount : 1;

        // 2. インベントリから減らす
        inventory.RemoveItem(slotIndex, dropCount);

        // 3. 控えておいたデータと個数を渡して生成する
        SpawnDropItem(targetData, dropCount);
    }

    private void SpawnDropItem(ItemData itemData, int amount)
    {
        if (dropItemPrefab == null) return;

        Vector3 spawnPos = attackOrigin.position + attackOrigin.forward * dropForwardOffset;
        DropItem dropped = Instantiate(dropItemPrefab, spawnPos, Quaternion.identity);

        // ★ここでプレハブの初期値を今捨てたアイテム・個数で上書きする！
        dropped.Initialize(itemData, amount);

        if (dropped.TryGetComponent<Rigidbody>(out var rb))
        {
            Vector3 throwDir = (attackOrigin.forward + Vector3.up * 0.25f).normalized;
            rb.linearVelocity = throwDir * dropThrowForce;
        }
    }

    // 各アクションから呼び出される具体的な受け皿ロジック
    //HP回復用
    public void HealHP(float heal)
    {
        p_date.HealthHeal(heal,0);
    }

    public void Heal(float amountHP,float amountStamina)
    {
        p_date.HealthHeal(amountHP,amountStamina);
    }

    public void Damage(float amount)
    {
        p_date.HealthDamege(amount);
    }

    public void RecoverStamina(float amount)
    {
        if (p_date != null)
        {
            p_date.StaminaRecover(amount);
        }
    }

    public bool ConsumeStamina(float amount)
    {
        if (p_date == null || p_date.currentStamina <= 0f) return false;

        p_date.StaminaConsume(amount);
        return true;
    }

    public void AddMaxStatus(float amountHP,float amountStamina)
    {
        p_date.AddMaxStatus(amountHP, amountStamina);
    }

    public void PerformMeleeAttack(int damage, float radius, string animTrigger)
    {
        Debug.Log($"[ナイフ] 威力: {damage} / 範囲: {radius}");
        Collider[] hits = Physics.OverlapSphere(attackOrigin.position + attackOrigin.forward, radius);
        foreach (var hit in hits)
        {
            if (hit.gameObject != gameObject)
            {
                Debug.Log($"近接ヒット: {hit.name}");
            }
        }
    }

    public void PlusScore(int p_score)
    {
        p_date.UpGoldScore(p_score);
    }

    public bool MinusScore(int m_score)
    {
        if (p_date.goldscore >= m_score)
        {
            p_date.PayGoldScore(m_score);
            return true;
        }
        else
        {
            Debug.Log($"お金が足りません");
            return false;
        }
    }



    /// <summary>
    /// 現在のステータスとインベントリをセッションデータに保存する
    /// </summary>
    public void SaveToSession()
    {
        if (GameSessionData.Instance == null) return;

        ItemInstance[] currentSlots = inventory != null ? inventory.Slots : null;
        GameSessionData.Instance.SaveSession(p_date.maxHp, p_date.currentHp, 
                                             p_date.maxStamina, p_date.currentStamina,
                                             p_date.goldscore,
                                             p_date.check,
                                             p_date.stagelvl, 
                                             currentSlots
                                             );
    }

    /// <summary>
    /// セッションデータからステータスとインベントリを復元する
    /// </summary>
    public void LoadFromSession()
    {
        if (GameSessionData.Instance == null || !GameSessionData.Instance.HasSavedData) return;

        p_date.maxHp = GameSessionData.Instance.MaxHp;
        p_date.currentHp = GameSessionData.Instance.CurrentHp;
        p_date.maxStamina = GameSessionData.Instance.MaxStamina;
        p_date.currentStamina = GameSessionData.Instance.CurrentStamina;
        p_date.goldscore = GameSessionData.Instance.GoldScore;
        p_date.check = GameSessionData.Instance.CheckScore;
        p_date.stagelvl = GameSessionData.Instance.LevelStage;

        if (inventory != null)
        {
            inventory.LoadSlots(GameSessionData.Instance.SavedSlots);
        }
    }
}