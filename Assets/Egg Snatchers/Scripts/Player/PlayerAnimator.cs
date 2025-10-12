using UnityEngine;
using Unity.Netcode;
using System;

/// <summary>
/// [RequireComponent]：确保该脚本所在的 GameObject 必须有 PlayerController 组件；
/// 职责单一：只负责动画，不处理游戏逻辑；
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : NetworkBehaviour, IGameStateListener {
    [Header(" Components ")]
    private PlayerController playerController;

    [Header(" Elements ")]
    [SerializeField] private Animator animator;

    private void Awake() {
        playerController = GetComponent<PlayerController>();

        // 事件订阅，注册三个回调
        playerController.onJumpStarted += Jump;
        playerController.onFallStarted += Fall;
        playerController.onLandStarted += Land;
    }

    private void OnDestroy() {
        // 事件取消订阅
        playerController.onJumpStarted -= Jump;
        playerController.onFallStarted -= Fall;
        playerController.onLandStarted -= Land;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        UpdateBlendTreeRpc();
    }

    /// <summary>
    /// 每帧更新：持续同步水平速度到动画系统；
    /// 混合树参数：xSpeed 用于控制Idle\Walk\Sprint动画的过渡;
    /// 读取公开属性：playerController.XSpeed（范围 [0, 1]）;
    /// </summary>
    [Rpc(SendTo.Everyone)]
    private void UpdateBlendTreeRpc() {
        animator.SetFloat("xSpeed", playerController.XSpeed);
    }

    private void Jump() {
        // animator.Play()：直接切换到指定动画状态
        animator.Play("Jump");
    }

    private void Fall() {
        animator.Play("Fall");
    }

    private void Land() {
        animator.Play("Land");
    }

    private void Win() {
        animator.transform.rotation = Quaternion.Euler(0, 180, 0);
        animator.Play("Win");
    }

    private void Lose() {
        animator.transform.rotation = Quaternion.Euler(0, 180, 0);
        animator.Play("Lose");
    }

    public void GameStateChangedCallback(GameState gameState) {
        if (gameState == GameState.Lose) {
            Lose();
        } else if (gameState == GameState.Win) {
            Win();
        }
    }
}
