using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using LitMotion;
using LitMotion.Extensions;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class MainGameUIManager : MonoBehaviour
{
    [Header("プレイヤー参照")]
    [SerializeField] private Player player;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private InventorySystem inventory;

    [Space(15)]
    [Header("スロットUI参照 (0~4: ホットバー / 5~25: インベントリ)")]
    [SerializeField] private Transform[] itemSlotsPos;
    [SerializeField] private Transform selectedImg;

    [Header("インベントリ開閉設定")]
    [SerializeField] private RectTransform inventoryPanel; // Slot5~25の親Panel
    [SerializeField] private float hiddenYOffset = -800f;  // 隠すときのY座標オフセット
    [SerializeField] private float panelAnimDuration = 0.25f;
    [SerializeField] private Ease panelEase = Ease.OutExpo;

    [Header("掴み中アイテム表示 (カーソル追従用)")]
    [SerializeField] private RectTransform heldItemRoot;   // カーソルに追従するUIオブジェクト
    [SerializeField] private Image heldItemIcon;
    [SerializeField] private Transform heldItemModelRoot;  // ★追加：掴み中の3Dモデル配置先
    [SerializeField] private TextMeshProUGUI heldItemAmountText;

    [Header("UI 3Dモデル表示設定")]
    [SerializeField] private float uiModelBaseScale = 50f;

    [Header("選択枠アニメーション設定")]
    [SerializeField] private float selectMoveDuration = 0.15f;
    [SerializeField] private Ease selectEase = Ease.OutExpo;



    [Header("コントローラー操作設定")]
    [SerializeField] private float navRepeatDelay = 0.35f; // 長押し時の連続移動開始までの時間
    [SerializeField] private float navRepeatRate = 0.12f;  // 連続移動の間隔
    private float nextNavTime = 0f;
    private bool wasNavigating = false;
    private bool isUsingGamepadInUI = false; // UI上で最後に使われたデバイス判定

    [Header("アイテムの説明関連")]
    [SerializeField] ItemDescriptionManager itemDescription;

    // キャッシュ
    private Image[] slotIcons;
    private TextMeshProUGUI[] slotAmountTexts;
    private Transform[] slotModelRoots;
    private GameObject[] slotModelInstances;
    private ItemData[] slotCachedData;
    private GameObject heldModelInstance;
    private ItemData heldCachedData;

    // 状態管理
    private bool isInventoryOpen = false;
    private Vector2 shownPanelPos;
    private Vector2 hiddenPanelPos;
    private int lastSelectedIndex = -1;
    private int hoveredSlotIndex = -1;
    private int lastHoveredInInventory = 0;

    // クリック掴み / ドラッグ中の状態
    private ItemInstance heldItem = null;
    private int draggingFromIndex = -1;

    private MotionHandle selectPosHandle;
    private MotionHandle selectScaleHandle;
    private MotionHandle panelMoveHandle;

    private void Awake()
    {
        if (player == null) player = FindFirstObjectByType<Player>();
        if (playerController == null) playerController = FindFirstObjectByType<PlayerController>();
        if (inventory == null) inventory = FindFirstObjectByType<InventorySystem>();

        CacheAndSetupSlots();

        if (inventoryPanel != null)
        {
            shownPanelPos = inventoryPanel.anchoredPosition;
            hiddenPanelPos = shownPanelPos + new Vector2(0f, hiddenYOffset);
            // 初期状態は画面下に隠しておく
            inventoryPanel.anchoredPosition = hiddenPanelPos;
        }

        UpdateHeldItemVisual();
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.OnInventoryChanged += UpdateAllSlotsUI;
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.OnInventoryChanged -= UpdateAllSlotsUI;
    }

    private void Start()
    {
        UpdateAllSlotsUI();

        if (playerController != null && itemSlotsPos.Length > 0)
        {
            int initIndex = Mathf.Clamp(playerController.SelectedSlotIndex, 0, itemSlotsPos.Length - 1);
            lastSelectedIndex = initIndex;
            if (selectedImg != null)
            {
                MoveSelectedIndicator(initIndex);
                // 開始時はアニメーションなしで即座に完了させる
                if (selectPosHandle.IsActive()) selectPosHandle.Complete();
                if (selectScaleHandle.IsActive()) selectScaleHandle.Complete();
            }
        }
    }

    private void Update()
    {
        // 1. 選択枠の追従ターゲット決定
        if (isInventoryOpen)
        {
            HandleGamepadNavigation();

            if (hoveredSlotIndex >= 0)
            {
                lastHoveredInInventory = hoveredSlotIndex;
                isUsingGamepadInUI = false;
            }

            int targetIndex = lastHoveredInInventory;
            if (targetIndex >= 0 && targetIndex < itemSlotsPos.Length)
            {
                if (panelMoveHandle.IsActive())
                {
                    // パネルスライド中はイージングを作り直さず、スロットにピタッと直接追従させる
                    SnapSelectedIndicator(targetIndex);
                    lastSelectedIndex = targetIndex;
                }
                else if (targetIndex != lastSelectedIndex)
                {
                    // 通常時は滑らかなアニメーションで移動
                    MoveSelectedIndicator(targetIndex);
                    lastSelectedIndex = targetIndex;
                    UpdateItemDescription(); // コントローラー等で選択先が変わったら説明更新
                }
            }

            HandleGamepadInventoryActions();
        }
        else
        {
            // インベントリを閉じている時は通常通りホットバーの選択スロットへ
            int targetIndex = playerController != null ? playerController.SelectedSlotIndex : 0;
            if (targetIndex != lastSelectedIndex && targetIndex >= 0 && targetIndex < itemSlotsPos.Length)
            {
                // ホイール等でスロットが切り替わった瞬間、
                // 前回のホットバー位置（本来の起点）が有効ならそこへ一瞬で合わせてから移動を開始する
                if (lastSelectedIndex >= 0 && lastSelectedIndex < inventory.MaxScrollSlots)
                {
                    SnapSelectedIndicator(lastSelectedIndex);
                }

                MoveSelectedIndicator(targetIndex);
                lastSelectedIndex = targetIndex;
            }
        } // ← ここで if (isInventoryOpen) ... else ... のブロックを閉じる！

        // 2. 掴んでいるアイテムの追従位置（スクリーン座標→ワールド座標変換に対応）
        if (heldItem != null && heldItemRoot != null)
        {
            if (isUsingGamepadInUI && lastHoveredInInventory >= 0 && lastHoveredInInventory < itemSlotsPos.Length)
            {
                // コントローラー時は選択中スロットの少し右上に表示（Canvas基準のローカル移動）
                heldItemRoot.position = itemSlotsPos[lastHoveredInInventory].position;
                heldItemRoot.anchoredPosition += new Vector2(25f, 25f);
            }
            else if (Mouse.current != null)
            {
                Vector2 screenPos = Mouse.current.position.ReadValue();
                Canvas rootCanvas = heldItemRoot.GetComponentInParent<Canvas>();
                Camera uiCam = (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    ? rootCanvas.worldCamera
                    : null;

                if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    heldItemRoot.parent as RectTransform, screenPos, uiCam, out Vector3 worldPos))
                {
                    heldItemRoot.position = worldPos;
                }
            }
        }

        // 3. インベントリ画面を開いている時の Q キー（ドロップ）処理
        if (isInventoryOpen && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            HandleInventoryDropInput();
        }

        // 4. アイテム説明パネルのカーソル追従更新
        if (isInventoryOpen && itemDescription != null)
        {
            UpdateDescriptionPosition();
        }
    }

    /// <summary>
    /// InputSystem の "Inventory" (Tabキー) から呼び出されるコールバック
    /// ※PlayerInput が UI 側ではなく Player 側にある場合は Player.cs からこのメソッドを呼んでください
    /// </summary>
    public void OnInventory(InputValue value)
    {
        if (!value.isPressed) return;
        ToggleInventory();
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;

        if (playerController != null)
        {
            playerController.SetInventoryOpenState(isInventoryOpen);
        }

        if (isInventoryOpen)
        {
            // ★修正：まず現在のマウスカーソル位置にスロットがあるか判定する
            int slotUnderMouse = GetSlotIndexUnderMouse();
            if (slotUnderMouse >= 0)
            {
                hoveredSlotIndex = slotUnderMouse;
                lastHoveredInInventory = slotUnderMouse;
                isUsingGamepadInUI = false;
            }
            else
            {
                // カーソル下にスロットがない場合（余白にいる・コントローラー操作時）はホットバー位置から開始
                hoveredSlotIndex = -1;
                lastHoveredInInventory = playerController != null ? playerController.SelectedSlotIndex : 0;
            }

            // 開いた瞬間に選択枠を即座に初期ターゲットへ合わせる
            lastSelectedIndex = lastHoveredInInventory;
            SnapSelectedIndicator(lastHoveredInInventory);
            UpdateItemDescription();
        }
        else
        {
            // 閉じるときにアイテムを掴んだままならインベントリに戻す
            ReturnHeldItemToInventory();
            hoveredSlotIndex = -1;
            draggingFromIndex = -1;
            if (itemDescription != null) itemDescription.HideDescription();

            // 閉じた瞬間にホットバーの選択スロットへ即座に戻す
            int hotbarIndex = playerController != null ? playerController.SelectedSlotIndex : 0;
            lastSelectedIndex = hotbarIndex;
            SnapSelectedIndicator(hotbarIndex);
        }

        // LitMotion で画面下へスライドイン / スライドアウト
        if (inventoryPanel != null)
        {
            if (panelMoveHandle.IsActive()) panelMoveHandle.Cancel();

            Vector2 targetPos = isInventoryOpen ? shownPanelPos : hiddenPanelPos;
            panelMoveHandle = LMotion.Create(inventoryPanel.anchoredPosition, targetPos, panelAnimDuration)
                .WithEase(panelEase)
                .WithOnComplete(() =>
                {
                    // パネル移動が終わった瞬間の最新スロット座標へ再吸着させる
                    int currentTarget = isInventoryOpen
                        ? lastHoveredInInventory
                        : (playerController != null ? playerController.SelectedSlotIndex : 0);
                    MoveSelectedIndicator(currentTarget);
                })
                .BindToAnchoredPosition(inventoryPanel);
        }
    }

    private void CacheAndSetupSlots()
    {
        int count = itemSlotsPos.Length;
        slotIcons = new Image[count];
        slotAmountTexts = new TextMeshProUGUI[count];
        slotModelRoots = new Transform[count];
        slotModelInstances = new GameObject[count];
        slotCachedData = new ItemData[count];

        for (int i = 0; i < count; i++)
        {
            Transform slotTr = itemSlotsPos[i];
            if (slotTr == null) continue;

            if (!slotTr.TryGetComponent<InventorySlotUI>(out var slotUI))
            {
                slotUI = slotTr.gameObject.AddComponent<InventorySlotUI>();
            }
            slotUI.Initialize(i, this);

            // アイコン用Image取得
            Transform iconTr = slotTr.Find("Icon");
            if (iconTr != null)
            {
                slotIcons[i] = iconTr.GetComponent<Image>();
            }
            else
            {
                Image[] imgs = slotTr.GetComponentsInChildren<Image>(true);
                if (imgs.Length > 1) slotIcons[i] = imgs[1];
            }

            // ★追加：3Dモデル配置用オブジェクト取得（"ModelRoot" がなければ自動生成）
            Transform modelRootTr = slotTr.Find("ModelRoot");
            if (modelRootTr == null)
            {
                GameObject rootObj = new GameObject("ModelRoot", typeof(RectTransform));
                rootObj.layer = slotTr.gameObject.layer; // ★この1行を追加（親スロットと同じUIレイヤーにする）
                rootObj.transform.SetParent(slotTr, false);
                rootObj.transform.localPosition = new Vector3(0f, 0f, -20f); // UIの手前に表示
                modelRootTr = rootObj.transform;
            }
            slotModelRoots[i] = modelRootTr;

            // 個数テキスト取得
            slotAmountTexts[i] = slotTr.GetComponentInChildren<TextMeshProUGUI>(true);
            if (slotAmountTexts[i] != null)
            {
                // 3Dモデル(Z = -20)よりも手前に描画されるようZ座標をマイナスにする
                Vector3 textPos = slotAmountTexts[i].transform.localPosition;
                textPos.z = -60f;
                slotAmountTexts[i].transform.localPosition = textPos;
            }
        }
    }

    public void UpdateAllSlotsUI()
    {
        if (inventory == null) return;

        for (int i = 0; i < itemSlotsPos.Length; i++)
        {
            ItemInstance item = inventory.GetItem(i);
            bool hasItem = (item != null && item.data != null && item.amount > 0);
            ItemData data = hasItem ? item.data : null;

            // ビジュアル更新（アイテムの種類が変わった時のみ3Dモデルを再生成）
            if (slotCachedData[i] != data)
            {
                slotCachedData[i] = data;

                if (slotModelInstances[i] != null)
                {
                    Destroy(slotModelInstances[i]);
                    slotModelInstances[i] = null;
                }

                bool show3DModel = hasItem && data.itemModel != null && !data.useSpriteInInventory;

                if (show3DModel)
                {
                    if (slotIcons[i] != null) slotIcons[i].enabled = false;
                    slotModelInstances[i] = SpawnUIModel(data, slotModelRoots[i]);
                }
                else
                {
                    if (slotIcons[i] != null)
                    {
                        slotIcons[i].sprite = hasItem ? data.icon : null;
                        slotIcons[i].enabled = hasItem;
                    }
                }
            }

            // 個数テキスト更新
            if (slotAmountTexts[i] != null)
            {
                if (hasItem && item.amount > 1)
                {
                    slotAmountTexts[i].text = item.amount.ToString();
                    slotAmountTexts[i].enabled = true;
                }
                else
                {
                    slotAmountTexts[i].text = "";
                    slotAmountTexts[i].enabled = false;
                }
            }
        }
    }

    private void MoveSelectedIndicator(int targetIndex)
    {
        if (selectedImg == null || targetIndex < 0 || targetIndex >= itemSlotsPos.Length) return;

        if (selectPosHandle.IsActive()) selectPosHandle.Cancel();
        if (selectScaleHandle.IsActive()) selectScaleHandle.Cancel();

        RectTransform targetSlot = itemSlotsPos[targetIndex] as RectTransform;
        RectTransform selectRect = selectedImg as RectTransform;

        if (targetSlot != null && selectRect != null && selectRect.parent != null)
        {
            // 1. ターゲットスロットの「視覚的な中心」のワールド座標を取得（Pivotの違いを吸収）
            Vector3 worldCenter = targetSlot.TransformPoint(targetSlot.rect.center);

            // 2. selectedImg の親基準のローカル座標に変換（Z座標のズレやカメラパースの影響を防止）
            Vector3 targetLocalPos = selectRect.parent.InverseTransformPoint(worldCenter);
            targetLocalPos.z = 0f; // Z座標を0に固定して手前・奥へのズレを防ぐ

            selectPosHandle = LMotion.Create(selectRect.localPosition, targetLocalPos, selectMoveDuration)
                .WithEase(selectEase)
                .BindToLocalPosition(selectRect);

            // スケールも親との比率を考慮して合わせる
            Vector3 targetLossyScale = targetSlot.lossyScale;
            Vector3 parentLossyScale = selectRect.parent.lossyScale;
            Vector3 targetLocalScale = new Vector3(
                parentLossyScale.x != 0 ? targetLossyScale.x / parentLossyScale.x : 1f,
                parentLossyScale.y != 0 ? targetLossyScale.y / parentLossyScale.y : 1f,
                1f
            );

            selectScaleHandle = LMotion.Create(selectRect.localScale, targetLocalScale, selectMoveDuration)
                .WithEase(selectEase)
                .BindToLocalScale(selectRect);
        }
        else
        {
            // RectTransformでない場合のフォールバック
            selectPosHandle = LMotion.Create(selectedImg.position, itemSlotsPos[targetIndex].position, selectMoveDuration)
                .WithEase(selectEase)
                .BindToPosition(selectedImg);

            selectScaleHandle = LMotion.Create(selectedImg.localScale, itemSlotsPos[targetIndex].localScale, selectMoveDuration)
                .WithEase(selectEase)
                .BindToLocalScale(selectedImg);
        }
    }

    // =========================================================
    // スロット操作ロジック（ホバー・クリック・ドラッグ＆ドロップ）
    // =========================================================

    public void OnSlotHoverEnter(int index)
    {
        if (!isInventoryOpen) return;
        hoveredSlotIndex = index;
        UpdateItemDescription();
    }

    public void OnSlotHoverExit(int index)
    {
        if (hoveredSlotIndex == index)
        {
            hoveredSlotIndex = -1;
            UpdateItemDescription(); //カーソルが外れたら非表示にする
        }
    }

    /// <summary>
    /// 左クリック：掴む / 置く / 合算 / 入れ替え / Shift+左クリックで半分掴む
    /// </summary>
    public void OnSlotLeftClick(int index)
    {
        if (!isInventoryOpen || inventory == null) return;
        if (draggingFromIndex != -1) return; // ドラッグ直後の誤発火防止
        bool isShift = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        ItemInstance slotItem = inventory.GetItem(index);

        //何も掴んでいない状態 -> スロットからアイテムを掴む
        if (heldItem == null)
        {
            if (slotItem == null || slotItem.data == null) return;

            if (isShift && slotItem.amount > 1)
            {
                // Shift + 左クリック：半分（切り上げ）だけ掴む
                int takeAmount = Mathf.CeilToInt(slotItem.amount / 2f);
                int remainAmount = slotItem.amount - takeAmount;

                heldItem = new ItemInstance(slotItem.data, takeAmount);
                inventory.RemoveItem(index, takeAmount);
            }
            else
            {
                // 通常左クリック：すべて掴む
                heldItem = new ItemInstance(slotItem.data, slotItem.amount);
                inventory.SetSlot(index, null);
            }
        }
        //すでにアイテムを掴んでいる状態 -> スロットへ置く / 合算 / 入れ替え
        else
        {
            if (slotItem == null || slotItem.data == null)
            {
                // 空スロットならそのまま置く
                inventory.SetSlot(index, heldItem);
                heldItem = null;
            }
            else if (slotItem.data == heldItem.data && slotItem.data.maxStackSize > 1 && slotItem.amount < slotItem.data.maxStackSize)
            {
                // 同じアイテムなら maxStackSize まで合算し、余りは掴んだまま残す
                int space = slotItem.data.maxStackSize - slotItem.amount;
                int addAmount = Mathf.Min(space, heldItem.amount);

                slotItem.amount += addAmount;
                heldItem.amount -= addAmount;

                if (heldItem.amount <= 0) heldItem = null;
                inventory.SetSlot(index, slotItem); // 更新通知を発火
            }
            else
            {
                // 違うアイテム（または満タン）なら入れ替え
                ItemInstance temp = new ItemInstance(slotItem.data, slotItem.amount);
                inventory.SetSlot(index, heldItem);
                heldItem = temp;
            }
        }

        UpdateHeldItemVisual();
    }

    // --- ドラッグ＆ドロップ ---

    public void OnSlotBeginDrag(int index)
    {
        if (!isInventoryOpen || inventory == null) return;
        if (heldItem != null) return; // すでにクリックで掴んでいる場合はそちらを優先

        ItemInstance slotItem = inventory.GetItem(index);
        if (slotItem == null || slotItem.data == null) return;

        draggingFromIndex = index;
        heldItem = new ItemInstance(slotItem.data, slotItem.amount);
        inventory.SetSlot(index, null);
        UpdateHeldItemVisual();
    }

    public void OnSlotDrop(int targetIndex)
    {
        if (!isInventoryOpen || inventory == null) return;
        if (draggingFromIndex == -1 || heldItem == null) return;

        // 元のスロットに一旦戻してから MoveOrSwapSlot で合算・入れ替えを処理
        inventory.SetSlot(draggingFromIndex, heldItem);
        heldItem = null;
        UpdateHeldItemVisual();

        inventory.MoveOrSwapSlot(draggingFromIndex, targetIndex);
        draggingFromIndex = -1;
    }

    public void OnSlotEndDrag(int index)
    {
        // スロット以外の場所（画面外など）でドロップされた場合は元のスロットに戻す
        if (draggingFromIndex != -1 && heldItem != null)
        {
            inventory.SetSlot(draggingFromIndex, heldItem);
            heldItem = null;
            UpdateHeldItemVisual();
        }
        draggingFromIndex = -1;
    }

    /// <summary>
    /// インベントリを開いている間の Q キーによるドロップ処理
    /// </summary>
    private void HandleInventoryDropInput()
    {
        if (player == null || inventory == null) return;
        bool isCtrl = Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed; // Ctrl+Q で全捨て（単押しQで1個捨て）

        //アイテムをカーソルで掴んでいる場合 -> 掴んでいるアイテムから捨てる
        if (heldItem != null)
        {
            int dropCount = isCtrl ? heldItem.amount : 1;
            player.DropItemDirect(heldItem.data, dropCount);
            heldItem.amount -= dropCount;

            if (heldItem.amount <= 0) heldItem = null;
            UpdateHeldItemVisual();
            return;
        }

        //スロットにカーソルを合わせている場合 -> そのスロットから捨てる
        if (hoveredSlotIndex >= 0 && hoveredSlotIndex < itemSlotsPos.Length)
        {
            ItemInstance targetItem = inventory.GetItem(hoveredSlotIndex);
            if (targetItem != null && targetItem.data != null && targetItem.amount > 0)
            {
                int dropCount = isCtrl ? targetItem.amount : 1;
                ItemData data = targetItem.data;

                inventory.RemoveItem(hoveredSlotIndex, dropCount);
                player.DropItemDirect(data, dropCount);
            }
        }
    }

    private void ReturnHeldItemToInventory()
    {
        if (heldItem == null || inventory == null) return;

        int remainder = inventory.AddItemAndGetRemainder(heldItem.data, heldItem.amount);
        if (remainder > 0 && player != null)
        {
            // インベントリが満杯で戻せない場合は足元にドロップ
            player.DropItemDirect(heldItem.data, remainder);
        }

        heldItem = null;
        UpdateHeldItemVisual();
    }

    private void UpdateHeldItemVisual()
    {
        if (heldItemRoot == null) return;

        bool hasHeld = (heldItem != null && heldItem.data != null && heldItem.amount > 0);
        heldItemRoot.gameObject.SetActive(hasHeld);

        ItemData data = hasHeld ? heldItem.data : null;
        if (heldCachedData != data)
        {
            heldCachedData = data;
            UpdateItemDescription(); //変更：掴んだ時・置いた時の説明更新

            if (heldModelInstance != null)
            {
                Destroy(heldModelInstance);
                heldModelInstance = null;
            }

            bool show3DModel = hasHeld && data.itemModel != null && !data.useSpriteInInventory;

            if (show3DModel)
            {
                if (heldItemIcon != null) heldItemIcon.enabled = false;
                Transform parent = heldItemModelRoot != null ? heldItemModelRoot : heldItemRoot;
                heldModelInstance = SpawnUIModel(data, parent);
            }
            else
            {
                if (heldItemIcon != null)
                {
                    heldItemIcon.enabled = hasHeld;
                    heldItemIcon.sprite = hasHeld ? data.icon : null;
                }
            }
        }



        if (hasHeld && heldItemAmountText != null)
        {
            heldItemAmountText.text = heldItem.amount > 1 ? heldItem.amount.ToString() : "";
        }
    }

    private GameObject SpawnUIModel(ItemData data, Transform parent)
    {
        if (data == null || data.itemModel == null || parent == null) return null;

        GameObject model = Instantiate(data.itemModel, parent);
        model.transform.localPosition = data.offsetPos * uiModelBaseScale;
        model.transform.localRotation = Quaternion.Euler(data.offsetRotation);
        model.transform.localScale = data.offsetScale * uiModelBaseScale;

        // UIレイヤーに変更し、当たり判定等を無効化
        int uiLayer = parent.gameObject.layer;
        foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
        {
            t.gameObject.layer = uiLayer;
        }
        foreach (var col in model.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
        }

        return model;
    }

    /// <summary>
    /// アニメーションを使わず即座にターゲットスロットへ選択枠を合わせる（パネル移動中・初期化用）
    /// </summary>
    private void SnapSelectedIndicator(int targetIndex)
    {
        if (selectedImg == null || targetIndex < 0 || targetIndex >= itemSlotsPos.Length) return;

        if (selectPosHandle.IsActive()) selectPosHandle.Cancel();
        if (selectScaleHandle.IsActive()) selectScaleHandle.Cancel();

        RectTransform targetSlot = itemSlotsPos[targetIndex] as RectTransform;
        RectTransform selectRect = selectedImg as RectTransform;

        if (targetSlot != null && selectRect != null && selectRect.parent != null)
        {
            Vector3 worldCenter = targetSlot.TransformPoint(targetSlot.rect.center);
            Vector3 targetLocalPos = selectRect.parent.InverseTransformPoint(worldCenter);
            targetLocalPos.z = 0f;
            selectRect.localPosition = targetLocalPos;

            Vector3 targetLossyScale = targetSlot.lossyScale;
            Vector3 parentLossyScale = selectRect.parent.lossyScale;
            selectRect.localScale = new Vector3(
                parentLossyScale.x != 0 ? targetLossyScale.x / parentLossyScale.x : 1f,
                parentLossyScale.y != 0 ? targetLossyScale.y / parentLossyScale.y : 1f,
                1f
            );
        }
        else
        {
            selectedImg.position = itemSlotsPos[targetIndex].position;
            selectedImg.localScale = itemSlotsPos[targetIndex].localScale;
        }
    }

    /// <summary>
    /// 現在のマウスカーソル位置にあるスロット番号を返す（なければ -1）
    /// </summary>
    private int GetSlotIndexUnderMouse()
    {
        if (Mouse.current == null || EventSystem.current == null || itemSlotsPos == null) return -1;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (var hit in results)
        {
            InventorySlotUI slotUI = hit.gameObject.GetComponentInParent<InventorySlotUI>();
            if (slotUI != null)
            {
                // itemSlotsPos の何番目に該当するか検索
                for (int i = 0; i < itemSlotsPos.Length; i++)
                {
                    if (itemSlotsPos[i] == slotUI.transform)
                    {
                        return i;
                    }
                }
            }
        }

        return -1;
    }

    // =========================================================
    // ★追加：コントローラー用インベントリ操作ロジック
    // =========================================================

    private void HandleGamepadNavigation()
    {
        if (Gamepad.current == null || itemSlotsPos == null || itemSlotsPos.Length == 0) return;

        // 左スティックと十字キーの両方から入力を取得
        Vector2 stick = Gamepad.current.leftStick.ReadValue();
        Vector2 dpad = Gamepad.current.dpad.ReadValue();
        Vector2 navInput = dpad.sqrMagnitude > 0.1f ? dpad : stick;

        if (navInput.magnitude < 0.5f)
        {
            wasNavigating = false;
            return;
        }

        isUsingGamepadInUI = true;
        hoveredSlotIndex = -1; // マウスホバー状態を解除

        if (!wasNavigating)
        {
            MoveSelectionByDirection(navInput);
            wasNavigating = true;
            nextNavTime = Time.unscaledTime + navRepeatDelay;
        }
        else if (Time.unscaledTime >= nextNavTime)
        {
            MoveSelectionByDirection(navInput);
            nextNavTime = Time.unscaledTime + navRepeatRate;
        }
    }

    /// <summary>
    /// 現在のスロット座標から、入力方向に最も近いスロットを探して移動する
    /// </summary>
    private void MoveSelectionByDirection(Vector2 dir)
    {
        if (lastHoveredInInventory < 0 || lastHoveredInInventory >= itemSlotsPos.Length)
        {
            lastHoveredInInventory = 0;
            return;
        }

        // 上下左右の4方向に正規化
        Vector2 cardinalDir = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(Mathf.Sign(dir.x), 0f)
            : new Vector2(0f, Mathf.Sign(dir.y));

        Vector3 currentPos = itemSlotsPos[lastHoveredInInventory].position;
        int bestIndex = -1;
        float bestScore = float.MaxValue;

        for (int i = 0; i < itemSlotsPos.Length; i++)
        {
            if (i == lastHoveredInInventory || itemSlotsPos[i] == null) continue;

            Vector3 diff = itemSlotsPos[i].position - currentPos;
            Vector2 diff2D = new Vector2(diff.x, diff.y);
            float dist = diff2D.magnitude;
            if (dist < 1f) continue;

            // 入力方向との一致度（内積）をチェック（約45度以内にあるスロットを対象）
            float dot = Vector2.Dot(diff2D.normalized, cardinalDir);
            if (dot > 0.6f)
            {
                // 距離が近く、かつ方向が真っ直ぐ一致しているスロットを優先
                float score = dist / (dot * dot);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestIndex = i;
                }
            }
        }

        if (bestIndex != -1)
        {
            lastHoveredInInventory = bestIndex;
        }
    }

    private void HandleGamepadInventoryActions()
    {
        if (Gamepad.current == null) return;

        // 南ボタン（Xbox: A / PS: ×）：通常の左クリックと同じ（掴む・置く・合算・入れ替え）
        if (Gamepad.current.buttonSouth.wasPressedThisFrame)
        {
            isUsingGamepadInUI = true;
            OnSlotLeftClick(lastHoveredInInventory);
        }

        // 北ボタン（Xbox: Y / PS: △）：半分掴む（Shift+左クリック相当）
        // ※Xボタン(buttonWest)はインベントリ開閉に使われているため、Yボタンに変更
        if (Gamepad.current.buttonNorth.wasPressedThisFrame)
        {
            isUsingGamepadInUI = true;
            PickHalfWithGamepad(lastHoveredInInventory);
        }

        // 右スティック押し込み（R3 / rightStickButton）：1個捨てる（Qキー相当）
        if (Gamepad.current.rightStickButton.wasPressedThisFrame)
        {
            isUsingGamepadInUI = true;
            int prevHover = hoveredSlotIndex;
            hoveredSlotIndex = lastHoveredInInventory;
            HandleInventoryDropInput();
            hoveredSlotIndex = prevHover;
        }

        // 東ボタン（Xbox: B / PS: ○）：インベントリを閉じる
        if (Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }

    private void PickHalfWithGamepad(int index)
    {
        if (inventory == null || heldItem != null) return;

        ItemInstance slotItem = inventory.GetItem(index);
        if (slotItem == null || slotItem.data == null) return;

        if (slotItem.amount > 1)
        {
            int takeAmount = Mathf.CeilToInt(slotItem.amount / 2f);
            heldItem = new ItemInstance(slotItem.data, takeAmount);
            inventory.RemoveItem(index, takeAmount);
        }
        else
        {
            heldItem = new ItemInstance(slotItem.data, slotItem.amount);
            inventory.SetSlot(index, null);
        }
        UpdateHeldItemVisual();
    }

    private void OnDestroy()
    {
        if (selectPosHandle.IsActive()) selectPosHandle.Cancel();
        if (selectScaleHandle.IsActive()) selectScaleHandle.Cancel();
        if (panelMoveHandle.IsActive()) panelMoveHandle.Cancel();
    }

    /// <summary>
    /// 現在の状況（掴み中 / ホバー中 / コントローラー選択中）に応じてアイテム説明を更新する
    /// </summary>
    private void UpdateItemDescription()
    {
        if (itemDescription == null) return;

        if (!isInventoryOpen)
        {
            itemDescription.HideDescription();
            return;
        }

        if (heldItem != null && heldItem.data != null)
        {
            itemDescription.ShowDescription(heldItem.data);
            UpdateDescriptionPosition(); // ★追加：表示した瞬間に位置確定
            return;
        }

        int targetIndex = isUsingGamepadInUI ? lastHoveredInInventory : hoveredSlotIndex;

        if (inventory != null && targetIndex >= 0 && targetIndex < itemSlotsPos.Length)
        {
            ItemInstance slotItem = inventory.GetItem(targetIndex);
            if (slotItem != null && slotItem.data != null && slotItem.amount > 0)
            {
                itemDescription.ShowDescription(slotItem.data);
                UpdateDescriptionPosition(); // ★追加：表示した瞬間に位置確定
                return;
            }
        }

        itemDescription.HideDescription();
    }

    /// <summary>
    /// 現在の入力デバイスに応じたスクリーン座標を取得し、説明パネルの位置を更新する
    /// </summary>
    private void UpdateDescriptionPosition()
    {
        if (itemDescription == null) return;

        if (isUsingGamepadInUI && lastHoveredInInventory >= 0 && lastHoveredInInventory < itemSlotsPos.Length)
        {
            // コントローラー操作時：選択中スロットのワールド座標をスクリーン座標に変換して渡す
            Canvas rootCanvas = itemDescription.GetComponentInParent<Canvas>();
            Camera uiCam = (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                ? rootCanvas.worldCamera
                : null;

            Vector2 slotScreenPos = RectTransformUtility.WorldToScreenPoint(uiCam, itemSlotsPos[lastHoveredInInventory].position);
            itemDescription.UpdatePosition(slotScreenPos);
        }
        else if (Mouse.current != null)
        {
            // マウス操作時：現在のカーソル座標をそのまま渡す
            itemDescription.UpdatePosition(Mouse.current.position.ReadValue());
        }
    }
}