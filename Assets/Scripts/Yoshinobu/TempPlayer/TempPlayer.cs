using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("参照")]
    private Player player;
    [SerializeField] private MainGameUIManager uiManager;
    private CharacterController characterController;
    private GameObject cam;

    [Header("移動パラメータ")]
    public float curSpeed;
    public float maxWalkSpeed = 7.5f;
    public float maxRunSpeed = 10.0f;
    public float gravity = 9.81f;
    public float jumpPow = 5.0f;
    public float acceleration = 20f;
    public float deceleration = 25f;
    public float slopeStickForce = 12f; // 坂に吸いつく力
    public float slopeSnapDistance = 0.5f; // 坂とみなして吸着する足元からの距離
    private Vector3 moveVelocity;
    private float verticalVelocity;
    private bool isJumping;

    [Header("スタミナ設定")]
    public float staminaDrainRate = 20f;      // ダッシュ中の1秒あたりの消費量
    public float staminaRecoverRate = 15f;    // 通常時の1秒あたりの回復量
    public float staminaRecoverDelay = 1.0f;  // 消費が終わってから回復し始めるまでの待機時間（秒）
    public float minStaminaToSprint = 10f;    // スタミナ切れ後、再びダッシュできる最低値

    private float staminaRecoverTimer;
    private bool isExhausted; // スタミナが0になって息切れ状態かどうか

    [Header("カメラ")]
    public Vector2 camDirection;
    public float mouseSensitivity = 0.15f;     // マウス用感度（Time.deltaTimeなし基準。現状の25に近い値に調整してください）
    public float gamepadRotateSpeed = 180f;    // コントローラー用回転速度（1秒あたりの角度）

    [Header("入力")]
    [SerializeField] private Vector2 inputL;
    [SerializeField] private Vector2 inputR;

    [Header("トグル")]
    public bool lockMouse = true;
    private bool isInventoryOpen = false;
    public bool IsInventoryOpen => isInventoryOpen;

    [Header("インベントリ設定")]
    [SerializeField] private int selectedSlotIndex = 0;
    public int SelectedSlotIndex => selectedSlotIndex;

    private PlayerInput input;
    private InputAction sprint;
    private InputAction jump;

    void Start()
    {
        Application.targetFrameRate = 60;

        player = GetComponent<Player>();
        input = GetComponent<PlayerInput>();
        sprint = input.actions["Sprint"];
        jump = input.actions["Jump"];
        cam = Camera.main.gameObject;
        characterController = GetComponent<CharacterController>();

        UpdateCursorLockState();
    }

    void Update()
    {
        PlayerMovement();

        Vector3 finalMove = moveVelocity;
        finalMove.y = verticalVelocity;
        characterController.Move(finalMove * Time.deltaTime);

        if (characterController.isGrounded && verticalVelocity <= 0f)
        {
            isJumping = false;
        }
    }

    public void PlayerMovement()
    {
        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        Vector3 inputDir = (forward * inputL.y + right * inputL.x).normalized;
        bool isMoving = inputL.magnitude > 0.1f;
        bool isSprintPressed = sprint.IsPressed();

        // ダッシュ可能か判定（インベントリが開いておらず、移動入力があり、息切れしていない）
        bool canSprint = player != null && !isInventoryOpen && isMoving && !isExhausted && player.CurrentStamina > 0f;
        bool isSprinting = isSprintPressed && canSprint;

        if (isSprinting)
        {
            // スタミナを消費
            player.ConsumeStamina(staminaDrainRate * Time.deltaTime);
            staminaRecoverTimer = staminaRecoverDelay;

            // 0になったら息切れ状態にする（少し回復するまで再ダッシュ不可）
            if (player.CurrentStamina <= 0f)
            {
                isExhausted = true;
                isSprinting = false;
            }
        }
        else
        {
            // ダッシュしていない間は遅延タイマーを減らし、0になったら回復
            if (staminaRecoverTimer > 0f)
            {
                staminaRecoverTimer -= Time.deltaTime;
            }
            else if (player != null)
            {
                player.RecoverStamina(staminaRecoverRate * Time.deltaTime);

                // 最低値まで回復したら息切れ解除
                if (isExhausted && player.CurrentStamina >= minStaminaToSprint)
                {
                    isExhausted = false;
                }
            }
        }

        curSpeed = isSprinting ? maxRunSpeed : maxWalkSpeed;
        float targetSpeed = isMoving ? curSpeed : 0f;

        Vector3 targetVelocity = inputDir * targetSpeed;
        float rate = (inputDir != Vector3.zero) ? acceleration : deceleration;
        moveVelocity = Vector3.MoveTowards(moveVelocity, targetVelocity, rate * Time.deltaTime);

        CalculateGravity();

        // インベントリを開いている間はカメラ回転を止める
        if (!isInventoryOpen)
        {
            // 現在の操作スキームがGamepadかどうか判定（Input Actionsのスキーム名に合わせて変更してください）
            bool isGamepad = input.currentControlScheme == "Gamepad";

            if (isGamepad)
            {
                // コントローラーは「角速度（度/秒）」なので Time.deltaTime を掛ける
                camDirection += inputR * gamepadRotateSpeed * Time.deltaTime;
            }
            else
            {
                // マウスは「移動量（Delta）」なので Time.deltaTime は掛けない
                camDirection += inputR * mouseSensitivity;
            }

            camDirection.y = Mathf.Clamp(camDirection.y, -80f, 80f);
            cam.transform.rotation = Quaternion.Euler(-camDirection.y, camDirection.x, 0.0f);
        }
    }

    private void CalculateGravity()
    {
        // 足元の地面情報を取得
        bool hasSlopeBelow = TryGetSlopeNormal(out Vector3 groundNormal);

        if (characterController.isGrounded)
        {
            if (jump.WasPressedThisFrame())
            {
                verticalVelocity = Mathf.Sqrt(jumpPow * 2f * gravity);
                isJumping = true;
            }
            else if (!isJumping)
            {
                // 坂の上にいて移動中なら強く押し付け、平地や停止中なら軽く(-2f)押し付ける
                bool isOnSlope = groundNormal != Vector3.up;
                verticalVelocity = (isOnSlope && moveVelocity.sqrMagnitude > 0.01f) ? -slopeStickForce : -2f;
            }
        }
        else
        {
            // ジャンプ中ではなく、かつ「すぐ下に歩ける角度の坂がある」場合のみスナップさせる
            // ※崖から出た場合は hasSlopeBelow が false になるため、ここを通らず自然な落下になる
            if (!isJumping && verticalVelocity <= 0f && verticalVelocity >= -slopeStickForce && hasSlopeBelow)
            {
                verticalVelocity = -slopeStickForce;
            }
            else
            {
                // 崖から歩き出した瞬間（押し付け力がかかっていた直後）は初速を0にリセットして自然落下させる
                if (!isJumping && Mathf.Approximately(verticalVelocity, -slopeStickForce))
                {
                    verticalVelocity = 0f;
                }

                verticalVelocity -= gravity * Time.deltaTime;
            }
        }
    }

    /// <summary>
    /// 足元に「歩行可能な坂」があるか判定し、その法線を取得する
    /// </summary>
    private bool TryGetSlopeNormal(out Vector3 normal)
    {
        normal = Vector3.up;

        // CharacterControllerの中心から真下へSphereCast（Raycastより段差の縁で抜けにくい）
        float radius = characterController.radius * 0.9f;
        float castDistance = (characterController.height * 0.5f) - radius + characterController.skinWidth + slopeSnapDistance;

        if (Physics.SphereCast(transform.position, radius, Vector3.down, out RaycastHit hit, castDistance))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);
            // CharacterControllerで登れる角度（Slope Limit）以内なら「坂」とみなす
            if (angle <= characterController.slopeLimit)
            {
                normal = hit.normal;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// インベントリ開閉状態に応じてカーソルロックを切り替える
    /// </summary>
    public void SetInventoryOpenState(bool isOpen)
    {
        isInventoryOpen = isOpen;
        lockMouse = !isOpen;
        UpdateCursorLockState();
    }

    private void UpdateCursorLockState()
    {
        if (lockMouse)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // --- アイテム操作の入力ハンドラ ---

    void OnUse(InputValue value)
    {
        // インベントリを開いている時はアイテム使用（攻撃・回復）を無効化
        if (isInventoryOpen) return;

        if (value.isPressed && player != null)
        {
            player.UseItem(selectedSlotIndex);
        }
    }

    void OnScroll(InputValue value)
    {
        if (isInventoryOpen) return;

        Vector2 scrollValue = value.Get<Vector2>();
        if (scrollValue.y != 0 && player != null && player.Inventory != null)
        {
            int maxSlots = player.Inventory.MaxScrollSlots;
            if (maxSlots <= 0) return;

            if (scrollValue.y > 0)
                selectedSlotIndex = (selectedSlotIndex - 1 + maxSlots) % maxSlots;
            else if (scrollValue.y < 0)
                selectedSlotIndex = (selectedSlotIndex + 1) % maxSlots;
        }
    }

    public void SelectSlot(int index)
    {
        selectedSlotIndex = index;
    }

    public void OnInventory(InputValue value)
    {
        if (value.isPressed && uiManager != null)
        {
            uiManager.ToggleInventory();
        }
    }
    void OnMove(InputValue value) => inputL = value.Get<Vector2>();
    void OnLook(InputValue value) => inputR = value.Get<Vector2>();
}