using UnityEngine;
using Unity.Netcode;
using System.Collections;

[RequireComponent(typeof(PlayerController), typeof(PlayerRenderer))]
public class PlayerDetection : NetworkBehaviour {
    [Header(" Components")]
    private PlayerController playerController;
    private PlayerRenderer playerRenderer;

    [Header(" Elements")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask trampolineMask;
    [SerializeField] private LayerMask powerupMask;
    [SerializeField] private LayerMask eggMask;
    [SerializeField] private BoxCollider boxCollider;
    [SerializeField] private CapsuleCollider capsuleCollider;

    [Header(" Settings")]
    private bool canStealEgg; // 控制偷蛋冷却时间
    public bool IsHoldingEgg { get; private set; }

    void Start() {
        canStealEgg = true;
        SetIsHoldingEggsRpc(false);

        playerController = GetComponent<PlayerController>();
        playerRenderer = GetComponent<PlayerRenderer>();
    }

    void Update() {
        if (!GameManager.instance.IsGameState()) {
            return;
        }

        DetectTrampolines();
        DetectPowerups();

        // 仅服务器执行检测逻辑
        if (IsServer) {
            DetectEggs();
        }
    }

    private void DetectTrampolines() {
        if (!IsGrounded()) {
            return;
        }

        if (Physics.OverlapBox(boxCollider.transform.position, boxCollider.size / 2, Quaternion.identity, trampolineMask).Length > 0) {
            playerController.Jump();
        }
    }

    private void DetectPowerups() {
        if (IsHoldingEgg) {
            return;
        }

        Collider[] detectedPowerups = DetectColliders(transform.position, powerupMask, out Collider powerup);

        if (powerup == null) {
            return;
        }

        GrabPowerup(powerup.GetComponent<Powerup>());
    }

    private void GrabPowerup(Powerup powerup) {
        Powerup.Type powerupType = powerup.PowerupType;

        if (IsServer) {
            powerup.Destroy();
        }

        switch (powerupType) {
            case Powerup.Type.Speed:
                playerController.SpeedUp();
                break;
            case Powerup.Type.Invisibility:
                playerRenderer.Hide();
                break;
        }
    }

    private void DetectEggs() {
        if (!canStealEgg || IsHoldingEgg) {
            return;
        }

        Collider[] detectedEggs = DetectColliders(transform.position, eggMask, out Collider egg);

        if (egg == null) {
            return;
        }

        // 无父物体：地上蛋，直接捡取
        // 有父物体且是玩家：从其他玩家偷取
        if (egg.transform.parent == null) {
            GrabEgg(egg);
        } else if (egg.transform.parent.TryGetComponent(out PlayerDetection playerDetection)) {
            StealEggFrom(playerDetection, egg);
        }
    }

    /// <summary>
    /// 偷取流程：1. 自己捡起蛋；2. 让其他玩家丢弃蛋；
    /// </summary>
    /// <param name="otherPlayerDetection">其他玩家的检测组件</param>
    /// <param name="egg">蛋的碰撞器</param>
    private void StealEggFrom(PlayerDetection otherPlayerDetection, Collider egg) {
        GrabEgg(egg);
        otherPlayerDetection.LoseEgg();
    }

    /// <summary>
    /// 丢失蛋后进入1秒冷却时间，防止立即重新偷取
    /// </summary>
    private void LoseEgg() {
        SetIsHoldingEggsRpc(false);
        canStealEgg = false;

        StartCoroutine(LoseEggCoroutine());
    }

    IEnumerator LoseEggCoroutine() {
        // 协程使用：WaitForSecondsRealtime 确保不受游戏暂停影响
        yield return new WaitForSecondsRealtime(1);
        canStealEgg = true;
    }

    private void GrabEgg(Collider egg) {
        egg.transform.SetParent(transform);
        egg.transform.localPosition = Vector3.up * 3.5f;

        SetIsHoldingEggsRpc(true);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SetIsHoldingEggsRpc(bool value) {
        IsHoldingEgg = value;
    }

    public bool CanGoThere(Vector3 targetPosition, out Collider firstCollider) {
        Collider[] detectedColliders = DetectColliders(targetPosition, groundMask, out firstCollider);
        return detectedColliders.Length <= 0;
    }

    /// <summary>
    /// 通用方法，可检测任意位置和层级的碰撞体
    /// </summary>
    /// <param name="position">检测位置</param>
    /// <param name="mask">检测层级</param>
    /// <param name="firstCollider">检测到的第一个碰撞体</param>
    /// <returns>检测到的碰撞体</returns>
    private Collider[] DetectColliders(Vector3 position, LayerMask mask, out Collider firstCollider) {
        Vector3 center = position + capsuleCollider.center;

        // Calculate the half height of the capsule collider, minus the radius
        float halfHeight = (capsuleCollider.height / 2) - capsuleCollider.radius;
        Vector3 offset = transform.up * halfHeight;
        Vector3 point0 = center + offset;
        Vector3 point1 = center - offset;

        Collider[] colliders = Physics.OverlapCapsule(point0, point1, capsuleCollider.radius, mask);

        if (colliders.Length > 0) {
            firstCollider = colliders[0];
        } else {
            firstCollider = null;
        }

        return colliders;
    }

    public bool IsGrounded() {
        return Physics.OverlapBox(boxCollider.transform.position, boxCollider.size / 2, Quaternion.identity, groundMask).Length > 0;
    }
}