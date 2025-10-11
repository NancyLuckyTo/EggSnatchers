using UnityEngine;
using System;
using Unity.Netcode;
using System.Collections;

public class PlayerController : NetworkBehaviour {
    enum PlayerState { Grounded, Air }
    private PlayerState playerState;
    [Header(" Components ")]
    [SerializeField] private PlayerDetection playerDetection;
    [Header(" Elements ")]
    [SerializeField] private BoxCollider groundDetector;
    [SerializeField] private LayerMask groundMask;

    [Header(" Settings ")]
    [SerializeField] private float maxMoveSpeed;
    [SerializeField] private float jumpSpeed;
    private float moveSpeed;
    public float XSpeed { get; private set; }
    private float ySpeed;

    // 观察者模式
    // Action 类型：C# 委托，可以注册多个方法（订阅者）
    // 事件命名规范：on + 动作名 + Started，清晰表达事件触发时机
    [Header(" Actions ")]
    public Action onJumpStarted;
    public Action onFallStarted;
    public Action onLandStarted;

    public static Action onSpawned;

    public override void OnNetworkSpawn() {
        base.OnNetworkSpawn();
        onSpawned?.Invoke();
    }

    void Start() {
        playerState = PlayerState.Grounded;
        moveSpeed = maxMoveSpeed;
    }

    void Update() {
        // 保证动画正确同步
        if (!IsOwner) {
            return;
        }

        MoveVertical();

        if (!GameManager.instance.IsGameState()) {
            return;
        }

        MoveHorizontal();
    }

    // Move the player horizontally
    private void MoveHorizontal() {
        // 从摇杆获取归一化的移动向量（范围 [-1, 1]）
        Vector2 moveVector = InputManager.instance.GetMoveVector();
        // 记录水平速度的绝对值，用于动画系统判断是否在移动
        UpdateXSpeedRpc(Mathf.Abs(moveVector.x));

        ManageFacing(moveVector.x);

        // 将归一化向量转换为实际移动速度
        moveVector.x *= moveSpeed;
        // 计算目标位置，物理公式：位置 = 初始位置 + 速度 × 时间
        float targetX = transform.position.x + moveVector.x * Time.deltaTime;
        // 创建目标位置，只修改X坐标
        Vector2 targetPosition = transform.position.With(x: targetX);
        // 碰撞预防：先检查目标位置是否可达
        if (playerDetection.CanGoThere(targetPosition, out Collider firstCollider)) {
            transform.position = targetPosition;
        }
    }

    private void ManageFacing(float xSpeed) {
        // 如果 xSpeed != 0：根据移动方向设置朝向（Mathf.Sign 返回 1 或 -1）
        // 如果 xSpeed == 0：待机状态，保持当前朝向（transform.localScale.x）
        float facing = xSpeed != 0 ? Mathf.Sign(xSpeed) : transform.localScale.x;
        // 通过缩放X轴实现翻转（1为右，-1为左）
        transform.localScale = transform.localScale.With(x: facing);
    }

    // Move the player vertically
    private void MoveVertical() {
        switch (playerState) {
            case PlayerState.Grounded:
                MoveVerticalGrounded();
                break;
            case PlayerState.Air:
                MoveVerticalAir();
                break;
        }
    }

    // 地面状态处理
    private void MoveVerticalGrounded() {
        if (!playerDetection.IsGrounded()) {
            StartFalling();
            return;
        }
    }

    private void MoveVerticalAir() {
        // 计算基于当前垂直速度的目标Y坐标
        float targetY = transform.position.y + ySpeed * Time.deltaTime;
        Vector3 targetPosition = transform.position.With(y: targetY);

        // 避免玩家悬浮或陷入地面
        if (!playerDetection.CanGoThere(targetPosition, out Collider firstCollider)) {
            float minY = firstCollider.ClosestPoint(transform.position).y;

            if (firstCollider != null) {
                // 如果检测到碰撞器，将玩家位置Y坐标设置为碰撞点的高度
                targetPosition.y = minY;
            } else {
                float maxY = firstCollider.ClosestPoint(transform.position).y;
                targetPosition.y = maxY - 2.4f;
                ySpeed = 0;
            }
        } else {
            // 如果没有碰撞，持续应用重力加速度
            ySpeed += Physics.gravity.y * Time.deltaTime;
        }

        transform.position = targetPosition;

        if (playerDetection.IsGrounded()) {
            Land();
        }
    }

    /// <summary>
    /// 触发时机：玩家从地面边缘走下悬崖；
    /// ?.Invoke()：空安全调用，如果没有订阅者也不会报错；
    /// 执行行顺序：先切换状态 → 再通知订阅者；
    /// </summary>
    private void StartFalling() {
        playerState = PlayerState.Air;

        // 事件传播：所有订阅 onFallStarted 的方法被调用
        onFallStarted?.Invoke();
    }

    private void Land() {
        playerState = PlayerState.Grounded;
        ySpeed = 0;

        onLandStarted?.Invoke();
    }

    public void Jump() {
        playerState = PlayerState.Air;
        ySpeed = jumpSpeed;

        onJumpStarted?.Invoke();
    }

    [Rpc(SendTo.Everyone)]
    private void UpdateXSpeedRpc(float xSpeed) {
        XSpeed = xSpeed;
    }

    Coroutine resetCoroutine;
    public void SpeedUp() {
        if (resetCoroutine != null) {
            StopCoroutine(resetCoroutine);
        }

        moveSpeed = maxMoveSpeed * 1.5f;
        resetCoroutine = StartCoroutine(ResetSpeedCoroutine());
    }

    IEnumerator ResetSpeedCoroutine() {
        yield return new WaitForSecondsRealtime(10);
        moveSpeed = maxMoveSpeed;
    }
}
