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
    public float slopeStickForce = 10f;
    private Vector3 moveVelocity;
    private float verticalVelocity;
    private bool isJumping;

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

        bool isSprintPressed = sprint.IsPressed();
        curSpeed = isSprintPressed ? maxRunSpeed : maxWalkSpeed;
        Vector3 inputDir = (forward * inputL.y + right * inputL.x).normalized;
        float targetSpeed = inputL.magnitude > 0.1f ? curSpeed : 0f;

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
        if (characterController.isGrounded)
        {
            // ジャンプ入力があった瞬間
            if (jump.WasPressedThisFrame())
            {
                verticalVelocity = Mathf.Sqrt(jumpPow * 2f * gravity);
                isJumping = true;
            }
            else if (!isJumping)
            {
                verticalVelocity = (moveVelocity.sqrMagnitude > 0.01f) ? -slopeStickForce : -2f;
            }
        }
        else
        {
            //坂を下り始めて一瞬浮いた（isGroundedがfalseになった）場合でも、ジャンプ中でなければ即座に下へ引き戻す
            if (!isJumping && verticalVelocity < 0f && IsGroundBelow())
            {
                verticalVelocity = -slopeStickForce;
            }
            else
            {
                verticalVelocity -= gravity * Time.deltaTime;
            }
        }
    }

    // ★追加：足元のすぐ近くに地面（坂）があるかを判定するメソッド
    private bool IsGroundBelow()
    {
        // カプセルの底面付近から真下に短いRayを飛ばす
        float rayLength = (characterController.height * 0.5f) + characterController.skinWidth + 0.5f;
        return Physics.Raycast(transform.position, Vector3.down, rayLength);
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